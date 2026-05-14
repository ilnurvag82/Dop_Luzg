using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly Database _db;

    public SalesController(Database db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_db.GetAllSales());
    }

    [HttpPost]
    public IActionResult Create([FromBody] Sale sale)
    {
        try
        {
            sale.SaleDateTime = DateTime.Now;
            _db.AddSale(sale);
            return Ok(new { message = "Продажа записана" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("machine/{machineId}")]
    public IActionResult GetByMachine(int machineId)
    {
        return Ok(_db.GetSalesByMachine(machineId));
    }
}