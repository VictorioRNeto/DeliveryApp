using DeliveryApp.Models;
using DeliveryApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace DeliveryApp.Controller;

[ApiController]
[Route("[controller]")]
public class EntregaController : ControllerBase
{
    private readonly EntregaService _service;

    public EntregaController(EntregaService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<Entrega>> Get() => _service.GetAll();

    [HttpGet("{id}")]
    public ActionResult<Entrega> Get(string id)
    {
        var entrega = _service.GetById(id);
        if (entrega == null) return NotFound();
        return entrega;
    }
    [HttpPost]
    public ActionResult<Entrega> Create(Entrega entrega)
    {
        _service.create(entrega);
        return CreatedAtAction(nameof(Get), new { id = entrega.Id }, entrega);
    }

    [HttpPut("{id}")]
    public IActionResult Update(string id, Entrega entregaIn)
    {
        var entrega = _service.GetById(id);
        if (entrega == null) return NotFound();
        _service.Update(id, entregaIn);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        var entrega = _service.GetById(id);
        if (entrega == null) return NotFound();
        _service.Remove(id);
        return NoContent();
    }
}
