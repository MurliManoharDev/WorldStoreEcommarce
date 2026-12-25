using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorldStore.DataAccess.Models;

namespace WorldStore.Business.IRepository
{
    public interface ICustomerRepository
    {
        List<Customer> GetAll();
        Customer GetBuyId();
        int Add(Customer cust);
        bool Update();
        bool Delete();
    }
}
