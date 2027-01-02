using System;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ridgeline.Web.ViewModels;

public class IndexViewModel
{
    public List<SelectListItem> Brands { get; set; } = new List<SelectListItem>();
    public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    public int? Brand { get; set; }
    public int? Category { get; set; }
}
