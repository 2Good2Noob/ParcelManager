using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParcelManager.DAL.EF;
using ParcelManager.Model.DataModels;
using ParcelManager.Services.Interfaces;
using ParcelManager.ViewModels.VM;

namespace ParcelManager.Services.ConcreteServices;

// =========================
// [ZADANIE 4.1] ParcelService - CRUD + Include(Address)
// =========================
public class ParcelService : BaseService, IParcelService
{
    public ParcelService(ApplicationDbContext db, IMapper mapper, ILogger<ParcelService> logger)
        : base(db, mapper, logger) { }

    public IEnumerable<ParcelVm> GetAll()
    {
        var entities = Db.Parcels
            .Include(x => x.Address)
            .AsNoTracking()
            .ToList();

        return Mapper.Map<IEnumerable<ParcelVm>>(entities);
    }

    public ParcelVm? GetById(Guid id)
    {
        var entity = Db.Parcels
            .Include(x => x.Address)
            .AsNoTracking()
            .FirstOrDefault(x => x.Id == id);

        return entity == null ? null : Mapper.Map<ParcelVm>(entity);
    }

    public ParcelVm AddOrUpdate(AddOrUpdateParcelVm vm)
    {
        if (vm == null) throw new ArgumentNullException(nameof(vm));

        var addressExists = Db.Addresses.Any(a => a.Id == vm.AddressId);
        if (!addressExists) throw new Exception("AddressId nie istnieje w bazie.");

        Parcel entity;

        if (!vm.Id.HasValue || vm.Id.Value == Guid.Empty)
        {
            entity = Mapper.Map<Parcel>(vm);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;

            Db.Parcels.Add(entity);
        }
        else
        {
            var existing = Db.Parcels.FirstOrDefault(x => x.Id == vm.Id.Value);
            if (existing == null) throw new Exception("Parcel nie istnieje.");

            existing.Title = vm.Title;
            existing.SenderName = vm.SenderName;
            existing.ReceiverName = vm.ReceiverName;
            existing.Status = vm.Status;
            existing.AddressId = vm.AddressId;

            entity = existing;
            Db.Parcels.Update(existing);
        }

        Db.SaveChanges();

        var entityWithAddress = Db.Parcels.Include(x => x.Address).First(x => x.Id == entity.Id);
        return Mapper.Map<ParcelVm>(entityWithAddress);
    }

    public bool Delete(Guid id)
    {
        var entity = Db.Parcels.FirstOrDefault(x => x.Id == id);
        if (entity == null) return false;

        Db.Parcels.Remove(entity);
        Db.SaveChanges();
        return true;
    }
}
