using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVida.Web.Controllers;

public class EspecialidadesController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Especialidades";

        Dictionary<int, int> contagemMedicosPorEspecialidade = ClinicaEmMemoria.Medicos
            .GroupBy(medico => medico.EspecialidadeId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Count());

        ViewData["ContagemMedicosPorEspecialidade"] = contagemMedicosPorEspecialidade;

        return View(ClinicaEmMemoria.Especialidades);
    }

    public IActionResult Details(int id)
    {
        var especialidade = ClinicaEmMemoria.Especialidades
            .FirstOrDefault(item => item.Id == id);

        if (especialidade is null)
        {
            return NotFound();
        }

        ViewData["Title"] = especialidade.Nome;

        return View(especialidade);
    }
}
