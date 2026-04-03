using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mixpanel.NET.Query
{
    public interface IQuery
    {
        string Query(string method, IDictionary<string, object> properties);
    }
}
