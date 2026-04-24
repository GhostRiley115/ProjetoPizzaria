using Microsoft.AspNetCore.Mvc;
using ProjetoPizzaria.Models;
using System.Security.Cryptography.X509Certificates;

namespace ProjetoPizzaria.Controllers
{
    public class PizzariaController : Controller
    {
        [HttpGet]
        public IActionResult NovoPedido()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Resumo(Pedido pedido) 
        {
            ViewBag.Total = pedido.CalcularValorTotal();
            return View(pedido);
        }
    }
}
