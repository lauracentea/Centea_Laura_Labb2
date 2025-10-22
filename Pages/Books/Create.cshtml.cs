using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Centea_Laura_Labb2.Data;
using Centea_Laura_Labb2.Models;

namespace Centea_Laura_Labb2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Centea_Laura_Labb2.Data.Centea_Laura_Labb2Context _context;

        public CreateModel(Centea_Laura_Labb2.Data.Centea_Laura_Labb2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
