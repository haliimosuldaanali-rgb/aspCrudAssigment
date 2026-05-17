using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class indexsModel : PageModel
{
    // Conncet Database
    private readonly AppDbContext _context;
    public indexsModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public List<Orders> user{get;set;}

    public void OnGet()
    {
        user=_context.Order.ToList();
    }

    
}