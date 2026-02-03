using System.Collections.Generic;
using Godot.Collections;

public class City
{
    private Dictionary city;

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
    public int BValue { get; set; }
    public int TValue { get; set; }
    public List<Airport> Airports { get; set; } = new();

    public City(Dictionary data)
    {
        Id = (int)(double)data["id"];
        Name = data["name"].AsString();
        Lat = (double)data["lat"];
        Lon = (double)data["lon"];
        BValue = (int)(double)data["bvalue"];
        TValue = (int)(double)data["tvalue"];

        Airports = new List<Airport>();
        foreach (Dictionary a in data["airports"].AsGodotArray())
        {
            Airports.Add(new Airport(
                a["name"].AsString(),
                (int)(double)a["slots"],
                a["code"].AsString()
            ));
        }
    }

    public override string ToString()
    {
        return $"{Name} ({Lat}, {Lon}) B:{BValue} T:{TValue} Airports:{Airports.Count}";
    }

}

public class Airport
{
    public string Name { get; set; } = string.Empty;
    public int Slots { get; set; }
    public string Code { get; set; } = string.Empty;

    public Airport(string name, int slots, string code)
    {
        Name = name;
        Slots = slots;
        Code = code;
    }
}
