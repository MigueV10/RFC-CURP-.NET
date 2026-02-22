using _02_razor.Data;
using _02_razor.Extra;
using _02_razor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace _02_razor.Pages
{
    public class CreateModel : PageModel
    {
        private readonly MiContexto _context;

        public CreateModel(MiContexto context)
        {
            _context = context;
        }

        [BindProperty]
        public Persona Persona { get; set; } = new();

        public SelectList Estados { get; private set; } = null!;
        public SelectList Generos { get; private set; } = null!;

        public IActionResult OnGet()
        {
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

            ReglasRFC.CompletarIdentificadores(Persona);

            _context.Personas.Add(Persona);
            await _context.SaveChangesAsync();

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
