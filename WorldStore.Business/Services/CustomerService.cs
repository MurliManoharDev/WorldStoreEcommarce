using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorldStore.Business.IRepository;
using WorldStore.Business.IServices;
using WorldStore.DataAccess.Models;
using WorldStore.Models;

namespace WorldStore.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public int Add(CustomerReqModel custReqModel)
        {
            var cust = new Customer();
            cust.Name = custReqModel.Name;
            cust.Address = custReqModel.Address;
            cust.Phone = custReqModel.Phone;
            var res = this._customerRepository.Add(cust);
            return res;
        }
    }
}
