using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mapping.Interfaces
{
    public interface IAccountStrategy
    {
        string Process(params string[] inputs);
    }

}
