using AssetFlow.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetFlow.Controllers;

public class AssetsController : Controller
{
    private static readonly List<AssetViewModel> SampleAssets = 
    [
        new() { Id = 1, AssetTag = "AST-2026-000001", Name = "Dell Latitude 5450", Category = "Laptop", Status = "In Stock", Location = "Lagos HQ" },
        new() { Id = 2, AssetTag = "AST-2026-000002", Name = "HP LaserJet Pro M402dn", Category = "Printer", Status = "Assigned", Location = "Abuja Branch" },
        new() { Id = 3, AssetTag = "AST-2026-000003", Name = "Samsung Odyssey Neo G9", Category = "Monitor", Status = "In Stock", Location = "Kano Office" },
        new() { Id = 4, AssetTag = "AST-2026-000004", Name = "Cisco Catalyst 9000", Category = "Network", Status = "In Stock", Location = "Lagos HQ" },
        new() { Id = 5, AssetTag = "AST-2026-000005", Name = "iPhone 13", Category = "Phone", Status = "In Repair", Location = "Abuja Branch" },
    ];

    public IActionResult Index() => View(SampleAssets);

    public IActionResult Details(int id)
    {
        var asset = SampleAssets.FirstOrDefault(a => a.Id == id);
        if (asset is null) return NotFound();
        return View(asset);
    }

    public IActionResult Create() => View(new AssetViewModel());
}