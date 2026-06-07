using Kolosium.DTOs;
using Kolosium.Exception;
using Kolosium.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kolosium.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(IDbService db) : ControllerBase
{
    // 1
    [HttpGet("{id:int}/purchases")]
    public async Task<IActionResult> GetCustomers(int id)
    {
        try
        {
            var c = await db.GetPurchasesForCustomerAsync(id);
            return Ok(c);
        }
        catch (DoesNotExistsException e)
        {
            return NotFound(e.Message);
        }
    }
    // 2
    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto dto)
    {
        try
        {
            await db.CreateCustomerAsync(dto);
            return Created();
        }
        catch (ClientIsMadeAlready e)
        {
            return Conflict(e.Message);
        }
        catch (DoesNotExistsException e)
        {
            return NotFound(e.Message);
        }
        catch (MaxFivePurchasesException e)
        {
            return BadRequest(e.Message);
        }


    }
}