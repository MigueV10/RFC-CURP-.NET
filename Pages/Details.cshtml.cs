using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _02_razor.Data;
using _02_razor.Models;

namespace _02_razor.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly _02_razor.Data.MiContexto _context;

        public DetailsModel(_02_razor.Data.MiContexto context)
        {
            _context = context;
        }

        public Persona Persona { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var persona = await _context.Personas.FirstOrDefaultAsync(m => m.ID == id);

            if (persona is not null)
            {
                Persona = persona;

                return Page();
            }

            return NotFound();
        }
    }
}