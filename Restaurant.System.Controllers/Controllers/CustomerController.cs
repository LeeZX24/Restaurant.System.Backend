using Microsoft.AspNetCore.Mvc;
using Restaurant.System.Controllers.Controllers.Base;

namespace Restaurant.System.Controllers.Controllers
{
    [ApiController]
    [Route("customer")]
    public class CustomerController: ApiControllerBase
    {
    //     [HttpGet("get")]
    //     public async Task<ActionResult<DropdownDto>> GetDropdownData()
    //     {
    //         try
    //         {
    //             var res = await _dropdownSelectionService.GetDropdownList();

    //             return Ok(res);
    //         }
    //         catch (UnauthorizedAccessException ex)
    //         {
    //             return Unauthorized(new { Message = ex.Message });
    //         }
    //         catch (Exception)
    //         {
    //             return StatusCode(500, new { Message = "Internal server error" }); // 500
    //         }
    //     }
    }
}