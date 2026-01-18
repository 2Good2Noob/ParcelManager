using ParcelManager.Model.DataModels;

namespace ParcelManager.ViewModels.VM;

// =========================
// [ZADANIE 4.1] ViewModel - ParcelVm (lista + detale)
// =========================
public class ParcelVm
{
    public Guid Id { get; set; }

    public string Title { get; set; } = default!;
    public string SenderName { get; set; } = default!;
    public string ReceiverName { get; set; } = default!;
    public StatusEnum Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid AddressId { get; set; }
    public AddressVm Address { get; set; } = default!;
}
