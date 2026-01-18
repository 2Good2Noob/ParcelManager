using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ParcelManager.Services.Interfaces;
using ParcelManager.ViewModels.VM;

namespace ParcelManager.Web.Controllers;

// =========================
// [ZADANIE 4.2] REST API - Parcel CRUD
// =========================
public class ParcelController : BaseApiController
{
    private readonly IParcelService _service;

    public ParcelController(ILogger<ParcelController> logger, IMapper mapper, IParcelService service)
        : base(logger, mapper)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var result = _service.GetById(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public IActionResult Create([FromBody] AddOrUpdateParcelVm vm)
        => Ok(_service.AddOrUpdate(vm));

    [HttpPut]
    public IActionResult Update([FromBody] AddOrUpdateParcelVm vm)
        => Ok(_service.AddOrUpdate(vm));

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
        => Ok(_service.Delete(id));
}
