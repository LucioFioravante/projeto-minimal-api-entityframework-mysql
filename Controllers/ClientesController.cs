using LojaApi.Data;
using LojaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _context;

    // Construtor que recebe o banco de dados via Injeção de Dependência
    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Clientes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
    {
        return await _context.Clientes.ToListAsync();
    }

    // GET: api/Clientes/5
    [HttpGet("{codigo}")]
    public async Task<ActionResult<Cliente>> GetCliente(int codigo)
    {
        var cliente = await _context.Clientes.FindAsync(codigo);

        if (cliente == null)
        {
            return NotFound(); // Retorna erro 404 se não achar
        }

        return cliente;
    }

    // POST: api/Clientes
    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        // Retorna status 201 (Created) e a URL para buscar o novo cliente
        return CreatedAtAction(nameof(GetCliente), new { codigo = cliente.Codigo }, cliente);
    }

    // PUT: api/Clientes/5
    [HttpPut("{codigo}")]
    public async Task<IActionResult> PutCliente(int codigo, Cliente cliente)
    {
        if (codigo != cliente.Codigo)
        {
            return BadRequest(); // O código da URL não bate com o do corpo da requisição
        }

        _context.Entry(cliente).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Clientes.Any(e => e.Codigo == codigo))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent(); // Status 204: Tudo certo, mas sem conteúdo para retornar
    }

    // DELETE: api/Clientes/5
    [HttpDelete("{codigo}")]
    public async Task<IActionResult> DeleteCliente(int codigo)
    {
        var cliente = await _context.Clientes.FindAsync(codigo);
        if (cliente == null)
        {
            return NotFound();
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}