using AzureBlobProject.Models;
using AzureBlobProject.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace AzureBlobProject.Controllers
{
    public class ContainerController : Controller
    {
        private readonly IContainserService _containserService;

        public ContainerController(IContainserService containserService)
        {
            _containserService = containserService;
        }

        public async Task<IActionResult> Index()
        {
            var allContainers = await _containserService.GetAllContainer();
            return View(allContainers);
        }
        public async Task<IActionResult> Create()
        {
            return View(new ContainerModel());
        }
        [HttpPost]
        public async Task<IActionResult> Create(ContainerModel containerModel)
        {
            await _containserService.DeleteContainr(containerModel.Name);
            await _containserService.CreateContainer(containerModel.Name);
            return RedirectToAction(nameof(Index));
        }
        //public async Task<IActionResult> Delete()
        //{
        //    var allContainers = await _containserService.GetAllContainer();
        //    return View(nameof(Index));
        //}

        public async Task<IActionResult> Delete(string containerName)
        {
            await _containserService.DeleteContainr(containerName);
            return RedirectToAction(nameof(Index));
        }
    }
}
