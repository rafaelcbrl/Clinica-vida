using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVida.Web.Controllers;

public class MedicosController : Controller
{
    public IActionResult Index(int? especialidadeId)
    {
        IEnumerable<Medico> medicos = ClinicaEmMemoria.Medicos;

        if (especialidadeId.HasValue)
        {
            medicos = medicos.Where(medico => medico.EspecialidadeId == especialidadeId.Value);
        }

        ViewData["Title"] = "Corpo clínico";
        ViewData["Especialidades"] = ClinicaEmMemoria.Especialidades;
        ViewData["EspecialidadeId"] = especialidadeId;
        ViewData["EspecialidadeSelecionada"] = especialidadeId.HasValue
            ? ClinicaEmMemoria.Especialidades.FirstOrDefault(especialidade => especialidade.Id == especialidadeId.Value)
            : null;

        return View(medicos.OrderBy(medico => medico.Nome).ToList());
    }

    public IActionResult Details(int id)
    {
        var medico = ClinicaEmMemoria.Medicos.FirstOrDefault(medico => medico.Id == id);

        if (medico is null)
        {
            return NotFound();
        }

        ViewData["Title"] = $"Detalhes de {medico.Nome}";

        return View(medico);
    }
}
