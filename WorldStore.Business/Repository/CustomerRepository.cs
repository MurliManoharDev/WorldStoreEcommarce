using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorldStore.Business.IRepository;
using WorldStore.DataAccess;
using WorldStore.DataAccess.Models;

namespace WorldStore.Business.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly WorldStoreDBcontext _worldStoreDBcontext;
        public CustomerRepository(WorldStoreDBcontext worldStoreDBcontext)
        {
            this._worldStoreDBcontext = worldStoreDBcontext;
        }
        public int Add(Customer cust)
        {
            cust.CreatedOn = DateTime.UtcNow;
            cust.UpdatedOn = DateTime.Now;
            this._worldStoreDBcontext.Customers.Add(cust);
            return this._worldStoreDBcontext.SaveChanges();

        }

        public bool Delete()
        {
            throw new NotImplementedException();
        }

        public List<Customer> GetAll()
        {
            return this._worldStoreDBcontext.Customers.ToList();
        }

        public Customer GetBuyId()
        {
            throw new NotImplementedException();
        }

        public bool Update()
        {
            throw new NotImplementedException();
        }
    }
}
