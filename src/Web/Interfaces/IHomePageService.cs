using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ridgeline.Web.ViewModels;

namespace Ridgeline.Web.Interfaces;

public interface IHomePageService
{
    Task<IndexViewModel> GetIndexViewModelAsync();
    Task<IEnumerable<SelectListItem>> GetBrandsAsync();
    Task<IEnumerable<SelectListItem>> GetCategoriesAsync();
}
