using Microsoft.AspNetCore.Mvc;
using PetCare.Application.DTOs;
using PetCare.Application.Interfaces;
using PetCare.Domain.Entities;

namespace PetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly IPetService _petService;

    public PetsController(IPetService petService)
    {
        _petService = petService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PetDto>>> GetAll()
    {
        var pets = await _petService.GetAllAsync();
        return Ok(pets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PetDto>> GetById(int id)
    {
        var pet = await _petService.GetByIdAsync(id);
        if (pet is null) return NotFound();
        return Ok(pet);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreatePetDto dto)
    {
        var id = await _petService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePetDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _petService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _petService.DeleteAsync(id);
        return NoContent();
    }
}
