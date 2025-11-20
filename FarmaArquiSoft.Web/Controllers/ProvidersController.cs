
using Microsoft.AspNetCore.Mvc;
using FarmaArquiSoft.Web.Services;
using FarmaArquiSoft.Web.DTOs;

namespace FarmaArquiSoft.Web.Controllers;

public class ProvidersController : Controller {
    private readonly ProviderService _service;
    public ProvidersController(ProviderService s){ _service=s; }

    public async Task<IActionResult> Index(){
        var items = await _service.GetAllAsync();
        return View(items);
    }

    public IActionResult Create(){ return View(); }

    [HttpPost]
    public async Task<IActionResult> Create(ProviderDTO dto){
        if(!ModelState.IsValid) return View(dto);
        await _service.CreateAsync(dto);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id){
        var p=await _service.GetAsync(id);
        return View(p);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProviderDTO dto){
        if(!ModelState.IsValid) return View(dto);
        await _service.UpdateAsync(dto);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id){
        await _service.DeleteAsync(id);
        return RedirectToAction("Index");
    }
}
