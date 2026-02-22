using _02_razor.Data;
using _02_razor.Extra;
using _02_razor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _02_razor.Pages
{
    public class EditModel : PageModel
    {
        private readonly MiContexto _context;

        public EditModel(MiContexto context)
        {
            _context = context;
        }

        [BindProperty]
        public Persona Persona { get; set; } = default!;

        public SelectList Estados { get; private set; } = null!;
        public SelectList Generos { get; private set; } = null!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var persona = await _context.Personas.FirstOrDefaultAsync(m => m.ID == id);
            if (persona == null)
            {
                return NotFound();
            }

            Persona = persona;
            CargarListas();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                CargarListas();
                return Page();
            }

            var personaDb = await _context.Personas.FirstOrDefaultAsync(p => p.ID == Persona.ID);
            if (personaDb == null)
            {
                return NotFound();
            }

            personaDb.Nombre = Persona.Nombre;
            personaDb.Ap1 = Persona.Ap1;
            personaDb.Ap2 = Persona.Ap2;
            personaDb.FechaNacimiento = Persona.FechaNacimiento;
            personaDb.Genero = Persona.Genero;
            personaDb.Estado = Persona.Estado;

            ReglasRFC.CompletarIdentificadores(personaDb);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Personas.Any(e => e.ID == Persona.ID))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToPage("./Index");
        }

        private void CargarListas()
        {
            Estados = new SelectList(_02_razor.Models.Persona.Estados, "Key", "Value", ReglasRFC.NormalizarEstadoClave(Persona.Estado));
            Generos = new SelectList(
                Enum.GetValues<_02_razor.Models.Persona.Generos>()
                    .Select(g => new { Value = g, Text = g.ToString() }),
                "Value",
                "Text",
                Persona.Genero);
        }
    }
}
