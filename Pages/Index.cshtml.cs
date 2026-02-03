using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace fishing.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public string? email {get; set;}
    
    
    [BindProperty]
    public string? password {get; set;}
    public void OnGet()
    {
        
    }

    public IActionResult OnPost()
    {
        
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError("", "Вы не ввели данные");
            return Page();
        }

        

        DataBase dataBase = new DataBase();
        var result_write = dataBase.WriteData(email, password);
        if (result_write == true)
        {
            return Redirect("/error");
        }

        return Redirect("/error_db");
    }
}
