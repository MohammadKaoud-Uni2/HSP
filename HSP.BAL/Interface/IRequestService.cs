using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.BAL.Interface
{
    public  interface IRequestService
    {
        public Task UpdateServiceProviderRating(string providerId);

    }
}
