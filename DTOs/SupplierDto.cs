using System;

namespace Client.DTOs;

public class SupplierDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Street { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string City { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Email { get; set; } = "";

}