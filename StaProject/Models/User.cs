using System.Text.Json.Serialization;

namespace StaProject.Models;

public sealed class User
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? MaidenName { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Username { get; set; }

    public string? Image { get; set; }

    public Hair? Hair { get; set; }

    public Address? Address { get; set; }
}

public sealed class Hair
{
    public string? Color { get; set; }

    public string? Type { get; set; }
}

public sealed class Address
{
    [JsonPropertyName("address")]
    public string? Street { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? StateCode { get; set; }

    public string? PostalCode { get; set; }

    public Coordinates? Coordinates { get; set; }

    public string? Country { get; set; }
}

public sealed class Coordinates
{
    public double Lat { get; set; }

    public double Lng { get; set; }
}
