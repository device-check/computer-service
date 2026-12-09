using shared_kernel.Exceptions.ApplicationLayerExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.Exceptions
{
    public class DuplicateEntityException : ApplicationLayerException
    {      

        public DuplicateEntityException(string? message) : base(message)
        {
        }
    }
}
