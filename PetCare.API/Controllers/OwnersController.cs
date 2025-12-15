using Microsoft.AspNetCore.Mvc;
using PetCare.Application.DTOs;
using PetCare.Application.Interfaces;
using PetCare.Application.Interfaces.Repositories;
using PetCare.Domain.Entities;

namespace PetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly IOwnerService _ownerService;
    public OwnersController(IOwnerService ownerRepository)
    {
        _ownerService = ownerRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Owner>>> GetAll()
    {
        var owners = await _ownerService.GetAllAsync();
        return Ok(owners);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Owner>> GetById(int id)
    {
        var owner = await _ownerService.GetByIdAsync(id);
        if (owner is null)
            return NotFound();

        return Ok(owner);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateOwnerDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var id = await _ownerService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }
   
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOwnerDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        dto.Id = id;
        await _ownerService.UpdateAsync(id,dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _ownerService.DeleteAsync(id);
        return NoContent();
    }
}
