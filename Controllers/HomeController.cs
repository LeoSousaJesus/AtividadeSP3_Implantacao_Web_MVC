using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {   
        Cliente cliente1 = new Cliente(1, "Leonardo Silva", "923.456.789-10", "leonrdosilva@gmail.com", "Rex");
        Cliente cliente2 = new Cliente(2, "Ricardo Souza", "021.157.710-15", "ricardosouza@gmail.com", "Chico");
        Cliente cliente3 = new Cliente(3, "Angela Braz", "221.481.009-22", "angelabraz@gmail.com", "Luna");
        Cliente cliente4 = new Cliente(4, "Mariana Lima", "159.753.258-30", "marianalima@hotmail.com", "Nina");
        Cliente cliente5 = new Cliente(5, "Carlos Mendes", "357.159.456-40", "carlosmendes@gmail.com", "Thor");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
        listaClientes.Add(cliente4);
        listaClientes.Add(cliente5);

        ViewBag.ListaClientes = listaClientes;


        Fornecedor fornecedor1 = new Fornecedor(1, "PetSupplies Ltda", "14.345.178/0001-90", "petsupplies@gmail.com");
        Fornecedor fornecedor2 = new Fornecedor(2, "AnimalCare SA", "22.156.789/0001-80", "animalcare@hotmail.com");
        Fornecedor fornecedor3 = new Fornecedor(3, "VetProducts ME", "31    .987.650/0001-70", "vetproductsme@gmail.com");    

        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);
        listaFornecedores.Add(fornecedor3);

        ViewBag.ListaFornecedores = listaFornecedores;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
