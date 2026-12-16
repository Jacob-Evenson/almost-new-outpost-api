using AlmostNewOutpost.Api.Models.Constants;
using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Controllers
{
    [ApiController]
    [Route("api/lookup/products")]
    public class LookupController : ControllerBase
    {
        private readonly LookupService _lookupService;

        public LookupController(LookupService lookupService)
        {
            _lookupService = lookupService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LookupDto>> GetLookupById([FromRoute] int id)
        {
            LookupDto? lookup = await _lookupService.GetLookupById(id);

            if (lookup == null)
            {
                return Problem(title: "Product not found.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(lookup);
        }
    }
}