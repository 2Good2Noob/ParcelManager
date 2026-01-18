using ParcelManager.Model.DataModels;

namespace ParcelManager.ViewModels.VM;

// =========================
// [ZADANIE 4.1] ViewModel - AddOrUpdateParcelVm (Create/Update)
// =========================
public class AddOrUpdateParcelVm
{
    public Guid? Id { get; set; }

    public string Title { get; set; } = default!;
    public string SenderName { get; set; } = default!;
    public string ReceiverName { get; set; } = default!;
    public StatusEnum Status { get; set; } = StatusEnum.Created;

    public Guid AddressId { get; set; }
}
