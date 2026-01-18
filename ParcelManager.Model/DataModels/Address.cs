namespace ParcelManager.Model.DataModels;

// =========================
// [ZADANIE 3.1] Model danych - encja Address
// =========================
public class Address
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string City { get; set; } = default!;
    public string ZipCode { get; set; } = default!;
    public string Street { get; set; } = default!;
    public string BuildingNumber { get; set; } = default!;
    public string? ApartmentNumber { get; set; }
    public string Country { get; set; } = default!;

    // Relacja 1 -> *
    public ICollection<Parcel> Parcels { get; set; } = new List<Parcel>();
}
