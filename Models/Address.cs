using System;

namespace Client.Models;

public class Address
{
    public Guid Id { get; set; }

    public string Street { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string City { get; set; } = "";
}
