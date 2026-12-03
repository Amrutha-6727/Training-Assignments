using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiVersioningExample.Models;
using Asp.Versioning;

namespace ApiVersioningExample.Controllers.V1
{
   [Route("api/v{version:apiVersion}/[controller]")]
   [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("1.1")]
    public class CustomersController : ControllerBase
    {
        private readonly List<Customer> _customers;
        public CustomersController()
        {
            _customers = new List<Customer>()
         {
             new(){CustomerId=1,ContactName="John Doe",city="Hyderabad" },
             new(){CustomerId=2,ContactName="Jane Smith",city="Los Angeles" },

         };

        }
        [MapToApiVersion("1.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public ActionResult<List<Customer>> Get()
        {
            return Ok(_customers);
        }
    
        [MapToApiVersion("1.1")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("{city:alpha}")]
        public ActionResult<List<Customer>> Get(string city)
        {
            return Ok(_customers.Where(c => c.city == city));
        }
    }
}

