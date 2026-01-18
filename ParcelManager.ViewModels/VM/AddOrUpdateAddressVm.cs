namespace ParcelManager.ViewModels.VM;

// =========================
// [ZADANIE 4.1] ViewModel - AddOrUpdateAddressVm (Create/Update)
// =========================
public class AddOrUpdateAddressVm
{
    public Guid? Id { get; set; }

    public string City { get; set; } = default!;
    public string ZipCode { get; set; } = default!;
    public string Street { get; set; } = default!;
    public string BuildingNumber { get; set; } = default!;
    public string? ApartmentNumber { get; set; }
    public string Country { get; set; } = default!;
}
