using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class deleteModel : PageModel
{
    // Connection
    private readonly AppDbContext _context;
    public deleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Orders user {get;set;}


    public void OnGet(int id)
    {
        user = _context.Order.Find(id);
    }

    public IActionResult OnPost()
    {

        _context.Order.Remove(user);
        _context.SaveChanges();
        return RedirectToPage("indexs");


    }
}