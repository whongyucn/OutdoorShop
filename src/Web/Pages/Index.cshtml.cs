using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ridgeline.Web.Interfaces;
using Ridgeline.Web.ViewModels;

namespace Ridgeline.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IHomePageService _service;

    public IndexModel(IHomePageService service)
    {
        _service = service;
    }

    public IndexViewModel VM { get; set; } = new IndexViewModel();

    public async Task OnGet(IndexViewModel vm)
    {
        VM = await _service.GetIndexViewModelAsync();
    }
}
