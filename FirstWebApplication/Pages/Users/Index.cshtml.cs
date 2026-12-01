using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FirstWebApplication.Model;

namespace FirstWebApplication.Pages.UserPages;

public class IndexModel : PageModel
{
    private readonly FirstWebApplicationContext _context;

    public IndexModel(FirstWebApplicationContext context)
    {
        _context = context;
    }

    public IList<User> User { get; set; } = default!;

    public async Task OnGetAsync()
    {
        User = await _context.User.ToListAsync();
    }
}
