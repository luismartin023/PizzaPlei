using System;
using System.Net.Http.Json;

namespace PizzaPlei;

public abstract class Pedido
{

    int Id_Cliente { get; set; }
    string Nombre { get; set; }
    string Tipo { get; set; }
    int Cantidad { get;  set; }
    decimal Precio { get; set; }
    decimal Total { get; set; }

    public Pedido(int id_Cliente, string nombre, string tipo, int cantidad, decimal precio, decimal total)
    {
        Id_Cliente = id_Cliente;
        Nombre = nombre;
        Tipo = tipo;
        Cantidad = cantidad;
        Precio = precio;
        Total = total;
    }
}

public class Pizza
{
    public string NombrePizza { get; set; }
    public string MasaPizza { get; set; }
    public string TamañoPizza { get; set; }


}
