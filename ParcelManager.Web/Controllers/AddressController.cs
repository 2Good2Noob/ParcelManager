using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ParcelManager.Services.Interfaces;
using ParcelManager.ViewModels.VM;

namespace ParcelManager.Web.Controllers;

// =========================
// [ZADANIE 4.2] REST API - Address CRUD
// =========================
public class AddressController : BaseApiController
{
    private readonly IAddressService _service;

    public AddressController(ILogger<AddressController> logger, IMapper mapper, IAddressService service)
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
    public IActionResult Create([FromBody] AddOrUpdateAddressVm vm)
        => Ok(_service.AddOrUpdate(vm));

    [HttpPut]
    public IActionResult Update([FromBody] AddOrUpdateAddressVm vm)
        => Ok(_service.AddOrUpdate(vm));

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
        => Ok(_service.Delete(id));
}
