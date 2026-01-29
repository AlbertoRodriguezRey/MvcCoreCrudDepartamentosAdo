using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentosController : Controller
    {
        RepositoryDepartamento repo;
        public IActionResult Index()
        {
            return View();
        }

        public DepartamentosController()
        {
            this.repo = new RepositoryDepartamento();
        }

        public async Task<IActionResult> Departamentos()
        {
            var departamentos = await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }

        public async Task<IActionResult> Details(int id)
        {
            Departamento dept = await this.repo.FindDepartamentoAsync(id);
            return View(dept);
        }   

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Departamento dept)
        {
            await this.repo.InsertDepartamentoAsync(dept.Dept_no, dept.Dnombre, dept.Loc);
            ViewData["MENSAJE"] = "Departamento insertado correctamente";
            return RedirectToAction("Departamentos");
        }

        public async Task<IActionResult> Edit(int id)
        {
            Departamento dept = await this.repo.FindDepartamentoAsync(id);
            return View(dept);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Departamento dept)
        {
            await this.repo.UpdateDepartamentoAsync(dept.Dept_no, dept.Dnombre, dept.Loc);
            ViewData["MENSAJE"] = "Departamento modificado correctamente";
            return RedirectToAction("Departamentos");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            ViewData["MENSAJE"] = "Departamento eliminado correctamente";
            return RedirectToAction("Departamentos");
        }
    }
}
