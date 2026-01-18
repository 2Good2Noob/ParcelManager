using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ParcelManager.Web.Controllers;

// =========================
// [ZADANIE 4.2] BaseApiController (wspólna baza dla API)
// =========================
[ApiController]
[Produces("application/json")]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected readonly ILogger Logger;
    protected readonly IMapper Mapper;

    protected BaseApiController(ILogger logger, IMapper mapper)
    {
        Logger = logger;
        Mapper = mapper;
    }
}
