using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Centea_Laura_Labb2.Data;
using Centea_Laura_Labb2.Models;

namespace Centea_Laura_Labb2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Centea_Laura_Labb2.Data.Centea_Laura_Labb2Context _context;

        public IndexModel(Centea_Laura_Labb2.Data.Centea_Laura_Labb2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book.ToListAsync();
        }
    }
}
