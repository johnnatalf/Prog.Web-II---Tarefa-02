using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Data;
using Projeto1_IF.Models;

namespace Projeto1_IF.Controllers
{
    public class TbProfissionalsController : Controller
    {
        private readonly db_IFContext _context;

        public TbProfissionalsController(db_IFContext context)
        {
            _context = context;
        }

        // GET: TBPROFISSIONALS
        public async Task<IActionResult> Index()
        {
            var dadosComRelacionamentos = _context.TbProfissional
                .Include(t => t.IdCidadeNavigation)
                .Include(t => t.IdContratoNavigation)
                .Include(t => t.IdTipoAcessoNavigation);

            return View(await dadosComRelacionamentos.ToListAsync());
        }

        // GET: TBPROFISSIONALS/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbprofissional = await _context.TbProfissional
                    .Include(t => t.IdCidadeNavigation)
                    .Include(t => t.IdContratoNavigation)
                    .Include(t => t.IdTipoAcessoNavigation)
                .FirstOrDefaultAsync(m => m.IdProfissional == id);

            if (tbprofissional == null)
            {
                return NotFound();
            }

            return View(tbprofissional);
        }

        [Authorize]
        // GET: TBPROFISSIONALS/Create
        public async Task<ActionResult> Create()
        {
            ViewData["IdCidade"] = new SelectList(_context.TbCidade, "IdCidade", "Nome");
            ViewData["IdPlano"] = new SelectList(_context.TbPlano, "IdPlano", "Nome");
            ViewData["IdTipoAcesso"] = new SelectList(_context.TbTipoAcesso, "IdTipoAcesso", "Nome");
            return View();
        }

        // POST: TBPROFISSIONALS/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdTipoProfissional,IdTipoAcesso,IdCidade,IdUser,Nome,Cpf,CrmCrn,Especialidade,Logradouro,Numero,Bairro,Cep,Cidade,Estado,Ddd1,Ddd2,Telefone1,Telefone2,Salario")] TbProfissional tbprofissional, [Bind("IdPlano")] TbContrato IdContratoNavigation)
        {
            ModelState.Remove("IdUser");
            ModelState.Remove("IdContrato");
    
            if (ModelState.IsValid)
            {
                // 1. Configura e adiciona o Contrato temporário gerado no formulário
                IdContratoNavigation.DataInicio = DateTime.UtcNow;
                IdContratoNavigation.DataFim = DateTime.UtcNow.AddMonths(1);
                _context.Add(IdContratoNavigation);
                await _context.SaveChangesAsync();

                // 2. Busca e vincula o Usuário Logado usando o ApplicationUser
                var userManager = HttpContext.RequestServices.GetService<UserManager<ApplicationUser>>();
                if (userManager != null && User.Identity?.Name != null)
                {
                    var user = await userManager.FindByNameAsync(User.Identity.Name);
                    if (user != null)
                    {
                        tbprofissional.IdUser = user.Id;
                    }
                }

                // 3. Vincula a FK gerada do contrato ao novo profissional e salva
                tbprofissional.IdContrato = IdContratoNavigation.IdContrato; // Corrigido o ponto "tb.Profissional"
                _context.Add(tbprofissional);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Se o modelo for inválido, recarrega os dropdowns e exibe os erros
            ViewData["IdCidade"] = new SelectList(_context.TbCidade, "IdCidade", "Nome", tbprofissional.IdCidade);
            ViewData["IdPlano"] = new SelectList(_context.TbPlano, "IdPlano", "Nome", IdContratoNavigation.IdPlano);
            ViewData["IdTipoAcesso"] = new SelectList(_context.TbTipoAcesso, "IdTipoAcesso", "Nome", tbprofissional.IdTipoAcesso);

            return View(tbprofissional);
        }

        // GET: TBPROFISSIONALS/Edit/5
        public async Task<IActionResult> Edit(int? idprofissional)
        {
            if (idprofissional == null)
            {
                return NotFound();
            }

            var tbprofissional = await _context.TbProfissional.FindAsync(idprofissional);
            if (tbprofissional == null)
            {
                return NotFound();
            }
            return View(tbprofissional);
        }

        // POST: TBPROFISSIONALS/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? idprofissional, [Bind("IdProfissional,IdTipoProfissional,IdContrato,IdTipoAcesso,IdCidade,IdUser,Nome,Cpf,CrmCrn,Especialidade,Logradouro,Numero,Bairro,Cep,Cidade,Estado,Ddd1,Ddd2,Telefone1,Telefone2,Salario")] TbProfissional tbprofissional)
        {
            if (idprofissional != tbprofissional.IdProfissional)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tbprofissional);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TbProfissionalExists(tbprofissional.IdProfissional))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tbprofissional);
        }

        // GET: TBPROFISSIONALS/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbprofissional = await _context.TbProfissional
                    .Include(t => t.IdCidadeNavigation)
                    .Include(t => t.IdContratoNavigation)
                    .Include(t => t.IdTipoAcessoNavigation)
                .FirstOrDefaultAsync(m => m.IdProfissional == id);

            if (tbprofissional == null)
            {
                return NotFound();
            }

            return View(tbprofissional);
        }

        // POST: TBPROFISSIONALS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var tbprofissional = await _context.TbProfissional.FindAsync(id);
            if (tbprofissional != null)
            {
                _context.TbProfissional.Remove(tbprofissional);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TbProfissionalExists(int? id)
        {
            return _context.TbProfissional.Any(e => e.IdProfissional == id);
        }
    }
}