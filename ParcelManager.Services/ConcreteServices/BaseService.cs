using AutoMapper;
using Microsoft.Extensions.Logging;
using ParcelManager.DAL.EF;

namespace ParcelManager.Services.ConcreteServices;

// =========================
// [ZADANIE 4.1] BaseService - wspólne zależności
// =========================
public abstract class BaseService
{
    protected readonly ApplicationDbContext Db;
    protected readonly IMapper Mapper;
    protected readonly ILogger Logger;

    protected BaseService(ApplicationDbContext db, IMapper mapper, ILogger logger)
    {
        Db = db;
        Mapper = mapper;
        Logger = logger;
    }
}
