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
    public class IndexModel : PageModel
    {
        private readonly _02_razor.Data.MiContexto _context;

        public IndexModel(_02_razor.Data.MiContexto context)
        {
            _context = context;
        }

        public IList<Persona> Persona { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Persona = await _context.Personas.ToListAsync();
        }
    }
}
