using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorldStore.Models;

namespace WorldStore.Business.IServices
{
    public interface ICustomerService
    {
        int Add(CustomerReqModel CustReqModel);
    }
}
