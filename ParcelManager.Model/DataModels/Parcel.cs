namespace ParcelManager.Model.DataModels;

// =========================
// [ZADANIE 3.1] Model danych - encja Parcel
// =========================
public class Parcel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = default!;
    public string SenderName { get; set; } = default!;
    public string ReceiverName { get; set; } = default!;
    public StatusEnum Status { get; set; } = StatusEnum.Created;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // FK
    public Guid AddressId { get; set; }
    public Address Address { get; set; } = default!;
}
