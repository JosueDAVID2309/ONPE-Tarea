using Microsoft.AspNetCore.Mvc;
using ONPE_tarea.Models;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ONPE_tarea.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Participacion() {
            VotosDAO votosDAO = new VotosDAO();
            List<Votos> votosTotal = votosDAO.ObtenerVotos();
            Votos votos = votosTotal[0];
            return View(votos);
        }

        [HttpGet]
        public IActionResult Participacion_total(string nivel,
            string nombre,
            int TV = 0,
            string PTV = "",
            int TA = 0,
            string PTA = "",
            int EH = 0)
        {

            VotosDAO votosDAO = new VotosDAO();
            List<Votos> lista = new List<Votos>();

            List<Votos> totalVotos = null;

            if (nivel == "nacional" || nivel == null)
            {
                lista = votosDAO.ObtenerVotosPeru();
                totalVotos = votosDAO.ObtenerVotos(1, 25);
                ViewBag.NivelActual = "departamento";
                ViewBag.TV = totalVotos[0].TotalVotos;
                ViewBag.PTV = totalVotos[0].PTotalVotos;
                ViewBag.TA = totalVotos[0].TotalAusentes;
                ViewBag.PTA = totalVotos[0].PTotalAusentes;
                ViewBag.EH = totalVotos[0].ElectoresHabiles;
            }
            else if (nivel == "continente")
            {
                lista = votosDAO.ObtenerVotosExtranjero();
                totalVotos = votosDAO.ObtenerVotos(26, 30);
                ViewBag.NivelActual = "departamento";
                ViewBag.TV = totalVotos[0].TotalVotos;
                ViewBag.PTV = totalVotos[0].PTotalVotos;
                ViewBag.TA = totalVotos[0].TotalAusentes;
                ViewBag.PTA = totalVotos[0].PTotalAusentes;
                ViewBag.EH = totalVotos[0].ElectoresHabiles;
            }
            else if (nivel == "departamento")
            {
                lista = votosDAO.ObtenerVotosDepartamento(nombre);
                ViewBag.NivelActual = "provincia";
                ViewBag.TV = TV;
                ViewBag.PTV = PTV;
                ViewBag.TA = TA;
                ViewBag.PTA = PTA;
                ViewBag.EH = EH;
            }
            else if (nivel == "provincia")
            {
                lista = votosDAO.ObtenerVotosProvincia(nombre);
                ViewBag.NivelActual = "distrito";
                ViewBag.TV = TV;
                ViewBag.PTV = PTV;
                ViewBag.TA = TA;
                ViewBag.PTA = PTA;
                ViewBag.EH = EH;
            }
            else if (nivel == "distrito")
            {
                lista = null;
                ViewBag.NivelActual = "distrito";
                ViewBag.TV = TV;
                ViewBag.PTV = PTV;
                ViewBag.TA = TA;
                ViewBag.PTA = PTA;
                ViewBag.EH = EH;
            }

            return View(lista);
        }

        [HttpGet]
        public IActionResult FiltroUbigeo(string Obtener, int id = 0)
        {
            FiltroDAO filtrar = new FiltroDAO();
            List<Filtro> filtros = new List<Filtro>();

            filtros = filtrar.ObtenerFiltros(Obtener, id);

            return View(filtros);
        }

        [HttpGet]
        public IActionResult ShowList()
        {
            VotosDAO votos = new VotosDAO();
            List<Votos> lista = votos.ObtenerVotosPeru(); 

            return View("~/Views/Home/verLista.cshtml" ,lista);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
