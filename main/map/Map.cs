using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;


public partial class Map : Node3D
{
    private MeshInstance3D globe;

    // Camera
    private Camera3D camera;
    private float zoom_distance = 11.2f;
    private double pitch = 0.0;
    private double yaw = 135.0;
    private Vector3 target = Vector3.Zero;
    private float min_zoom = 5.5f;
    private float max_zoom = 13.5f;
    private float zoom_speed = 0.3f;
    private bool rotating = false;
    private Vector2 last_mouse_pos = Vector2.Zero;
    private float rotation_speed = 0.002f;
    private float min_pitch = Mathf.DegToRad(-75);
    private float max_pitch = Mathf.DegToRad(75);

    // City data
    private List<City> city_data = [];
    private PackedScene CityMarker = GD.Load<PackedScene>("res://main/map/CityMarker.tscn");

    public RouteData route_data;


    public override void _Ready()
    {
        route_data = new RouteData();
        globe = GetNode<MeshInstance3D>("Globe");
        camera = GetNode<Camera3D>("Camera");
        LoadGlobe();
        LoadCities();
        SetCities();
        UpdateCameraPosition();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent)
        {
            if (mouseEvent.ButtonIndex == MouseButton.Left)
            {
                rotating = mouseEvent.Pressed;
                last_mouse_pos = mouseEvent.Position;
            }
            else if (mouseEvent.ButtonIndex == MouseButton.WheelUp && mouseEvent.Pressed)
            {
                ZoomCamera(-zoom_speed);
            }
            else if (mouseEvent.ButtonIndex == MouseButton.WheelDown && mouseEvent.Pressed)
            {
                ZoomCamera(zoom_speed);
            }
        }

        if (@event is InputEventMouseMotion mouseMotionEvent && rotating)
        {
            Vector2 delta = mouseMotionEvent.Relative;
            yaw -= delta.X * rotation_speed;
            pitch = Mathf.Clamp(pitch - delta.Y * rotation_speed, min_pitch, max_pitch);
            UpdateCameraPosition();
        }
    }

    public void UpdateCameraPosition()
    {
        Vector3 direction = new Vector3(
            (float)(Mathf.Cos(pitch) * Mathf.Sin(yaw)),
            (float)Mathf.Sin(pitch),
            (float)(Mathf.Cos(pitch) * Mathf.Cos(yaw))
        );

        camera.GlobalPosition = target + (-direction * zoom_distance);
        camera.LookAt(target, Vector3.Up);
    }

    public void ZoomCamera(double amount)
    {
        zoom_distance = Mathf.Clamp((float)(zoom_distance + amount), min_zoom, max_zoom);
        UpdateCameraPosition();
    }

    public void LoadGlobe()
    {
        var mat = new StandardMaterial3D();
        mat.AlbedoTexture = GD.Load<Texture2D>("res://assets/world.png");

        globe.MaterialOverride = mat;
        globe.Scale = new Vector3(14f, 14f, 14f);
    }


    public void LoadCities()
    {
        Godot.Collections.Array data = (Godot.Collections.Array)Utils.LoadJson("res://data/cities.json")["cities"];
        foreach (Dictionary city in data)
        {
            City _city = new City(city);
            city_data.Add(_city);

        }
    }

    public void SetCities()
    {
        foreach (City city in city_data)
        {
            PackedScene markerScene = GD.Load<PackedScene>("res://main/map/CityMarker.tscn");
            var marker = markerScene.Instantiate<CityMarker>();
            Vector3 pos = LatLonToXyz((float)city.Lat, (float)city.Lon, false);
            Vector3 dot_position = pos.Normalized() * globe.Scale.Length() * 0.02065f;
            globe.AddChild(marker);
            marker.routeData = route_data;
            marker.SetMeta("lat", city.Lat);
            marker.SetMeta("lon", city.Lon);
            marker.Scale = new Vector3(0.4f, 0.4f, 0.4f);
            marker.SetUp(dot_position, city);

            Label3D label = new();
            pos = LatLonToXyz((float)city.Lat, (float)city.Lon, true);
            label.Text = city.Name;
            label.PixelSize = 0.000075f;
            label.Billboard = BaseMaterial3D.BillboardModeEnum.Enabled;
            label.Position = pos.Normalized() * (float)globe.Scale.Length() * 0.0208f;
            label.RotateObjectLocal(Vector3.Up, (float)Math.PI);
            globe.AddChild(label);
        }
    }

    public Vector3 LatLonToXyz(float lat, float lon, bool label = true)
    {
        float adjustedLat = label ? lat + 0.6f : lat;
        float latRad = Mathf.DegToRad(adjustedLat);

        float adjustedLon = lon + 90.4f;
        float lonRad = Mathf.DegToRad(adjustedLon);

        Aabb aabb = globe.Mesh.GetAabb();
        float radius = aabb.Size.Length() / 2.0f;

        float x = radius * Mathf.Cos(latRad) * Mathf.Cos(lonRad);
        float y = radius * Mathf.Sin(latRad);
        float z = -radius * Mathf.Cos(latRad) * Mathf.Sin(lonRad);

        return new Vector3(x, y, z);
    }

}
