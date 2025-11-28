using Medgrupo.API.DTOs.Contato;
using Medgrupo.Domain.Entities;
using Medgrupo.Domain.Extensions;
using Medgrupo.Persistence.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Medgrupo.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly ILogger<ContatoController> _logger;
        private readonly MedgrupoDbContext _context;

        public ContatoController(ILogger<ContatoController> logger, MedgrupoDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet(Name = "GetAll")]
        public async Task<ActionResult<IEnumerable<Contato>>> GetAll()
        {
            try
            {
                var contatos = await _context.Contatos.ToListAsync();

                _logger.LogInformation("Listados {Count} contatos", contatos.Count);

                return Ok(contatos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar contatos");
                return StatusCode(500, "Erro interno ao listar contatos");
            }
        }

        [HttpGet("{id}", Name = "GetById")]
        public async Task<ActionResult<Contato>> GetById(string id)
        {
            try
            {
                var contato = await _context.Contatos.FindAsync(id);

                if (contato == null)
                {
                    _logger.LogWarning("Contato não encontrado: {Id}", id);
                    return NotFound($"Contato com ID {id} não encontrado");
                }

                var response = new ContatoResponseDto
                {
                    Id = contato.Id,
                    Nome = contato.Nome,
                    DataNascimento = contato.DataNascimento,
                    Sexo = contato.Sexo,
                    Idade = contato.DataNascimento.CalcularIdade(),
                    CreatedAt = contato.CreatedAt,
                    UpdatedAt = contato.UpdatedAt
                };

                _logger.LogInformation("Contato encontrado: {Id}", id);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar contato: {Id}", id);
                return StatusCode(500, "Erro interno ao buscar contato");
            }
        }

        [HttpPost(Name = "Create")]
        public async Task<ActionResult<Contato>> Create([FromBody] CreateContatoDto createContatoDto)
        {
            try
            {
                var contato = new Contato
                {
                    Nome = createContatoDto.Nome,
                    DataNascimento = createContatoDto.DataNascimento,
                    Sexo = createContatoDto.Sexo
                };

                await _context.Contatos.AddAsync(contato);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Contato criado com sucesso: {Id}", contato.Id);

                return CreatedAtAction(nameof(Create), new { id = contato.Id }, contato);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar contato");
                return StatusCode(500, "Erro interno ao criar contato");
            }
        }

        [HttpDelete("{id}", Name = "Deactivate")]
        public async Task<ActionResult> Deactivate(string id)
        {
            try
            {
                var contato = await _context.Contatos.FindAsync(id);

                if (contato == null)
                {
                    _logger.LogWarning("Contato não encontrado para desativação: {Id}", id);
                    return NotFound($"Contato com ID {id} não encontrado");
                }

                contato.IsDeleted = true;
                contato.DeletedAt = DateTime.UtcNow;
                contato.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Contato desativado com sucesso: {Id}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao desativar contato: {Id}", id);
                return StatusCode(500, "Erro interno ao desativar contato");
            }
        }

        [HttpDelete("{id}/permanent", Name = "Delete")]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                var contato = await _context.Contatos.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == id);

                if (contato == null)
                {
                    _logger.LogWarning("Contato não encontrado para exclusão: {Id}", id);
                    return NotFound($"Contato com ID {id} não encontrado");
                }

                _context.Contatos.Remove(contato);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Contato excluído permanentemente: {Id}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir contato: {Id}", id);
                return StatusCode(500, "Erro interno ao excluir contato");
            }
        }
    }
}
