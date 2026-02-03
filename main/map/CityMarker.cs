using Godot;
using System;

public partial class CityMarker : StaticBody3D
{
    private StandardMaterial3D material = new();
    private MeshInstance3D dot_mesh;
    private MeshInstance3D ring = new();
    private CollisionShape3D collision_shape;
    private City city;
    [Export] private MeshInstance3D globe;

    public RouteData routeData { get; set; }


    private float radius = 0.0037f;
    private float height = 0.001f;

    public override void _Ready()
    {
        dot_mesh = GetNode<MeshInstance3D>("dot_mesh");
        ring = GetNode<MeshInstance3D>("ring");
        collision_shape = GetNode<CollisionShape3D>("collision_shape");
        material.AlbedoColor = new Color(1.0f, 0.0f, 0.0f);
        InputEvent += OnInputEvent;
        globe = (MeshInstance3D)this.GetParent().GetParent().FindChild("Globe");

    }

    private void OnInputEvent(Node camera, InputEvent @event, Vector3 eventPosition, Vector3 normal, long shapeIdx)
    {
        if (@event is InputEventMouseButton mouseEvent)
        {
            if (mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
            {
                OnMarkerClicked();
            }
        }
    }


    public void SetUp(Vector3 position, City _city)
    {
        Position = position;
        Vector3 normal = position.Normalized();
        LookAt(Position + normal, Vector3.Up);
        RotateObjectLocal(Vector3.Right, Mathf.Pi / 2);
        city = _city;
        if (dot_mesh != null)
        {
            dot_mesh.Mesh = new CylinderMesh();
            dot_mesh.MaterialOverride = material;
            CylinderMesh cylinder_mesh = (CylinderMesh)dot_mesh.Mesh;
            cylinder_mesh.TopRadius = radius;
            cylinder_mesh.BottomRadius = radius;
            cylinder_mesh.Height = height;
            cylinder_mesh.RadialSegments = 64;
        }

        if (ring != null)
        {
            ring.Name = "Name";
            StandardMaterial3D ring_mat = new();
            ring_mat.AlbedoColor = Colors.Green;
            ring.MaterialOverride = ring_mat;
            CylinderMesh ring_mesh = new();
            ring_mesh.TopRadius = (float)(radius * 1.5);
            ring_mesh.BottomRadius = (float)(radius * 1.5);
            ring_mesh.Height = (float)(height * 0.01);
            ring_mesh.RadialSegments = 64;
            ring.Mesh = ring_mesh;
            ring.Visible = false;
            AddChild(ring);
        }

        if (collision_shape != null)
        {
            collision_shape.Shape = new CylinderShape3D();
            CylinderShape3D cylinder_shape = (CylinderShape3D)collision_shape.Shape;
            cylinder_shape.Radius = radius + 0.0005f;
            cylinder_shape.Height = height;
            Position = position;
        }

    }

    private void OnMarkerClicked()
    {
        if (routeData.from == null)
        {
            routeData.from = city;
            ring.Visible = true;

        }
        else if (routeData.to == null)
        {
            routeData.to = city;
            ring.Visible = true;
            var line_scene = GD.Load<PackedScene>("res://main/map/LineDrawer.tscn");
            var line_drawer = line_scene.Instantiate<LineDrawer>();
            var pos1 = LatLonToXyz((float)routeData.from.Lat, (float)routeData.from.Lon, false);
            var pos2 = LatLonToXyz((float)routeData.to.Lat, (float)routeData.to.Lon, false);
            float radius = globe.Scale.Length() * 0.02065f;

            var line = line_drawer.GenerateCurvedLine(pos1, pos2, radius);
            globe.AddChild(line);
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
