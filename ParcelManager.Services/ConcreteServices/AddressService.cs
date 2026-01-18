using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParcelManager.DAL.EF;
using ParcelManager.Model.DataModels;
using ParcelManager.Services.Interfaces;
using ParcelManager.ViewModels.VM;

namespace ParcelManager.Services.ConcreteServices;

// =========================
// [ZADANIE 4.1] AddressService - CRUD
// =========================
public class AddressService : BaseService, IAddressService
{
    public AddressService(ApplicationDbContext db, IMapper mapper, ILogger<AddressService> logger)
        : base(db, mapper, logger) { }

    public IEnumerable<AddressVm> GetAll()
    {
        var entities = Db.Addresses.AsNoTracking().ToList();
        return Mapper.Map<IEnumerable<AddressVm>>(entities);
    }

    public AddressVm? GetById(Guid id)
    {
        var entity = Db.Addresses.AsNoTracking().FirstOrDefault(x => x.Id == id);
        return entity == null ? null : Mapper.Map<AddressVm>(entity);
    }

    public AddressVm AddOrUpdate(AddOrUpdateAddressVm vm)
    {
        if (vm == null) throw new ArgumentNullException(nameof(vm));

        Address entity = Mapper.Map<Address>(vm);

        if (!vm.Id.HasValue || vm.Id.Value == Guid.Empty)
        {
            entity.Id = Guid.NewGuid();
            Db.Addresses.Add(entity);
        }
        else
        {
            Db.Addresses.Update(entity);
        }

        Db.SaveChanges();
        return Mapper.Map<AddressVm>(entity);
    }

    public bool Delete(Guid id)
    {
        var entity = Db.Addresses.FirstOrDefault(x => x.Id == id);
        if (entity == null) return false;

        Db.Addresses.Remove(entity);
        Db.SaveChanges();
        return true;
    }
}
