using ParcelManager.ViewModels.VM;

namespace ParcelManager.Services.Interfaces;

// =========================
// [ZADANIE 4.1] Service - IParcelService (CRUD)
// =========================
public interface IParcelService
{
    IEnumerable<ParcelVm> GetAll();
    ParcelVm? GetById(Guid id);
    ParcelVm AddOrUpdate(AddOrUpdateParcelVm vm);
    bool Delete(Guid id);
}
