using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorldStore.Business.IRepository;
using WorldStore.Business.IServices;
using WorldStore.Business.Repository;
using WorldStore.DataAccess.Models;
using WorldStore.Models;

namespace WorldStoreEcommarce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            //var custList = this._customerService.GetAll();
            //return Ok(custList);
            return Ok();
        }

        [HttpPost]
        public IActionResult Add(CustomerReqModel custReqModel)
        {
            var res = this._customerService.Add(custReqModel);
            return Ok(res);
        }
    }
}
