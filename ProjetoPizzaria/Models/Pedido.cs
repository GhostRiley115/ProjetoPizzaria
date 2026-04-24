using Microsoft.AspNetCore.Mvc.Formatters;

namespace ProjetoPizzaria.Models
{
    public class Pedido
    {
        public string? Tamanho { get; set; }
        public List<string>? Opcionais { get; set; }
        public string? Endereco { get; set; }
        public double ValorEntrega { get; set; } = 10.00;

        public double CalcularValorTotal()
        {
            double total = 0;

            total += Tamanho switch
            {
                "Pequena" => 30.00,
                "Media" => 50.00,
                "Grande" => 60.00,
                 _=> 0
            };
            total += Opcionais.Count * 6.00;

            total += ValorEntrega;

            return total;
        }
    }

}
