using Godot;
using Godot.Collections;

public static class Utils
{
    public static Dictionary LoadJson(string filePath)
    {
        var file = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PrintErr("Failed to open file: ", filePath);
            return new Dictionary();
        }

        string jsonText = file.GetAsText();
        file.Close();

        Variant result = Json.ParseString(jsonText);

        if (result.VariantType == Variant.Type.Dictionary)
        {
            return result.AsGodotDictionary();
        }

        GD.PrintErr("JSON root is not a Dictionary");
        return new Dictionary();
    }
}
