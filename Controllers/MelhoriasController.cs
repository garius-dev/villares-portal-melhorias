using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalMelhorias.Data;
using PortalMelhorias.Models;

namespace PortalMelhorias.Controllers;

[Authorize]
public class MelhoriasController : Controller
{
    private readonly AppDbContext _db;

    public MelhoriasController(AppDbContext db) => _db = db;

    private int? UsuarioAtualId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    // GET: /Melhorias
    public async Task<IActionResult> Index(string? busca, StatusMelhoria? status)
    {
        var query = _db.Melhorias
            .Include(m => m.Usuario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(m => m.Titulo.Contains(busca) || m.Descricao.Contains(busca));

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);

        var lista = await query
            .OrderByDescending(m => m.DataCriacao)
            .ToListAsync();

        // Estatísticas (sobre toda a base, não sobre o filtro) para os KPIs
        ViewBag.TotalGeral = await _db.Melhorias.CountAsync();
        ViewBag.TotalAnalise = await _db.Melhorias.CountAsync(m => m.Status == StatusMelhoria.EmAnalise);
        ViewBag.TotalAprovadas = await _db.Melhorias.CountAsync(m => m.Status == StatusMelhoria.Aprovada);
        ViewBag.TotalConcluidas = await _db.Melhorias.CountAsync(m => m.Status == StatusMelhoria.Concluida);

        ViewData["Busca"] = busca;
        ViewData["StatusFiltro"] = status;
        return View(lista);
    }

    // GET: /Melhorias/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var melhoria = await _db.Melhorias
            .Include(m => m.Usuario)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (melhoria is null) return NotFound();
        return View(melhoria);
    }

    // GET: /Melhorias/Create
    public IActionResult Create() => View(new Melhoria());

    // POST: /Melhorias/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Melhoria melhoria)
    {
        if (!ModelState.IsValid)
            return View(melhoria);

        melhoria.DataCriacao = DateTime.Now;
        melhoria.UsuarioId = UsuarioAtualId;

        _db.Melhorias.Add(melhoria);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Melhoria cadastrada com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Melhorias/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var melhoria = await _db.Melhorias.FindAsync(id);
        if (melhoria is null) return NotFound();
        return View(melhoria);
    }

    // POST: /Melhorias/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Melhoria melhoria)
    {
        if (id != melhoria.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(melhoria);

        var existente = await _db.Melhorias.FindAsync(id);
        if (existente is null) return NotFound();

        existente.Titulo = melhoria.Titulo;
        existente.Descricao = melhoria.Descricao;
        existente.Categoria = melhoria.Categoria;
        existente.Prioridade = melhoria.Prioridade;
        existente.Status = melhoria.Status;
        existente.BeneficioEsperado = melhoria.BeneficioEsperado;
        existente.SetorResponsavel = melhoria.SetorResponsavel;
        existente.DataAtualizacao = DateTime.Now;

        await _db.SaveChangesAsync();

        TempData["Sucesso"] = "Melhoria atualizada com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Melhorias/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var melhoria = await _db.Melhorias
            .Include(m => m.Usuario)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (melhoria is null) return NotFound();
        return View(melhoria);
    }

    // POST: /Melhorias/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var melhoria = await _db.Melhorias.FindAsync(id);
        if (melhoria is not null)
        {
            _db.Melhorias.Remove(melhoria);
            await _db.SaveChangesAsync();
            TempData["Sucesso"] = "Melhoria excluída.";
        }
        return RedirectToAction(nameof(Index));
    }
}
