using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyFirstWebApp.Data;
using MyFirstWebApp.Models;


namespace MyFirstWebApp.Pages;

public class IndexModel : PageModel
{
    
    private readonly AppDbContext _context;
    public IndexModel(AppDbContext context)
    {
        _context = context;
    }
    
    //private static List<string> _names = new List<string>();
    
    //public string Message { get; set; } = string.Empty ;

    [BindProperty]    
    public string? UserName { get; set; }

    [TempData]
    public string Message { get; set; }

    //public List<string> Names => _names;
    public List<NameEntry> Names { get; set; } = new();

    public void OnGet()
    {
        Names = _context.Names.ToList();
    }

    public IActionResult OnPost()
    {
        // Message = "Hello " + UserName;
        if (!string.IsNullOrWhiteSpace(UserName))
        {
            _context.Names.Add(new NameEntry { Name = UserName });
            _context.SaveChanges();
            Message = "Hello " + UserName;
        }  
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int index)
    {
        var item = _context.Names
            .OrderBy(n => n.Id)
            .Skip(index)
            .FirstOrDefault();  

        if (item != null)
        {
            _context.Names.Remove(item);
            _context.SaveChanges();
            Message = "Name deleted";
        }

        return RedirectToPage();

    }
}
