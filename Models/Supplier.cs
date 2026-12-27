using System;
using System.Collections.Generic;

namespace Client.Models;

public class Supplier
{
    public Guid Id { get; set; }

    public string Name { get; set; } = "";

    public Guid AddressId { get; set; }
    public Address Address { get; set; } = null!;

    public string ContactPerson { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Email { get; set; } = "";

    public ICollection<Ingredients> Ingredients { get; set; }
        = new List<Ingredients>();
}