using System;
using Godot;

public partial class LineDrawer : MeshInstance3D
{
    [Export] private Color color = Colors.White;
    [Export] private int segments = 32;
    [Export] private float thickness = 0.001f;

    private StandardMaterial3D line_material;

    public override void _Ready()
    {
        line_material = new StandardMaterial3D();
        line_material.VertexColorUseAsAlbedo = true;
        line_material.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
        line_material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
        MaterialOverride = line_material;
    }

    public LineDrawer GenerateCurvedLine(Vector3 from, Vector3 to, float globeRadius)
    {
        Vector3 start = from.Normalized();
        Vector3 end = to.Normalized();

        SurfaceTool st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.TriangleStrip);

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float line_offset = 0.0005f * globeRadius;
            Vector3 interpDir = start.Slerp(end, t);
            Vector3 interp = interpDir * (globeRadius + line_offset);
            float nextT = Mathf.Min(t + 0.01f, 1f);
            Vector3 nextDir = start.Slerp(end, nextT);
            Vector3 tangent = (nextDir - interpDir).Normalized();

            Vector3 normal = interpDir;

            Vector3 bitangent = normal.Cross(tangent).Normalized();

            Vector3 offset = bitangent * (thickness * 0.5f);

            st.SetColor(color);
            st.AddVertex(interp + offset);

            st.SetColor(color);
            st.AddVertex(interp - offset);
        }

        Mesh = st.Commit();
        return this;
    }

}
