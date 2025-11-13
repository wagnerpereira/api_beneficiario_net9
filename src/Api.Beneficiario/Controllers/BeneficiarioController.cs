using Microsoft.AspNetCore.Mvc;

namespace Api.Beneficiario.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BeneficiarioController : ControllerBase
{
    private readonly ILogger<BeneficiarioController> _logger;

    public BeneficiarioController(ILogger<BeneficiarioController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        _logger.LogInformation("Getting all beneficiarios");

        // Exemplo de retorno
        var beneficiarios = new[]
        {
            new { Id = 1, Nome = "João Silva", CPF = "123.456.789-00" },
            new { Id = 2, Nome = "Maria Santos", CPF = "987.654.321-00" }
        };

        return Ok(beneficiarios);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        _logger.LogInformation("Getting beneficiario with id: {Id}", id);

        var beneficiario = new { Id = id, Nome = "João Silva", CPF = "123.456.789-00" };
        return Ok(beneficiario);
    }

    [HttpPost]
    public IActionResult Create([FromBody] BeneficiarioCreateDto dto)
    {
        _logger.LogInformation("Creating new beneficiario: {Nome}", dto.Nome);

        var beneficiario = new { Id = 3, dto.Nome, dto.CPF };
        return CreatedAtAction(nameof(GetById), new { id = 3 }, beneficiario);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] BeneficiarioCreateDto dto)
    {
        _logger.LogInformation("Updating beneficiario with id: {Id}", id);

        var beneficiario = new { Id = id, dto.Nome, dto.CPF };
        return Ok(beneficiario);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _logger.LogInformation("Deleting beneficiario with id: {Id}", id);
        return NoContent();
    }
}

public record BeneficiarioCreateDto(string Nome, string CPF);
