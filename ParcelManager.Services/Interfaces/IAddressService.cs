using ParcelManager.ViewModels.VM;

namespace ParcelManager.Services.Interfaces;

// =========================
// [ZADANIE 4.1] Service - IAddressService (CRUD)
// =========================
public interface IAddressService
{
    IEnumerable<AddressVm> GetAll();
    AddressVm? GetById(Guid id);
    AddressVm AddOrUpdate(AddOrUpdateAddressVm vm);
    bool Delete(Guid id);
}
