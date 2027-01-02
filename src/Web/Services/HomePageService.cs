using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ridgeline.ApplicationCore.Entities;
using Ridgeline.ApplicationCore.Interfaces;
using Ridgeline.Web.Interfaces;
using Ridgeline.Web.ViewModels;

namespace Ridgeline.Web.Services;

public class HomePageService : IHomePageService
{
    private readonly IRepositoryBase<Brand> _brandRepository;
    private readonly IRepositoryBase<Category> _categoryRepository;

    public HomePageService(IRepositoryBase<Brand> brandRepository, IRepositoryBase<Category> categoryRepository)
    {
        _brandRepository = brandRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IndexViewModel> GetIndexViewModelAsync()
    {
        var vm = new IndexViewModel
        {
            Brands = (await GetBrandsAsync()).ToList(),
            Categories = (await GetCategoriesAsync()).ToList()
        };
        return vm;
    }

    public async Task<IEnumerable<SelectListItem>> GetBrandsAsync()
    {
        var brands = await _brandRepository.ListAllAsync();
        var items = brands
            .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Name })
            .OrderBy(b => b.Text)
            .ToList();
        items.Insert(0, new SelectListItem { Value = null, Text = "All", Selected = true });
        return items;
    }

    public async Task<IEnumerable<SelectListItem>> GetCategoriesAsync()
    {
        var categories = await _categoryRepository.ListAllAsync();
        var items = categories
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .OrderBy(c => c.Text)
            .ToList();
        items.Insert(0, new SelectListItem { Value = null, Text = "All", Selected = true });
        return items;
    }
}
