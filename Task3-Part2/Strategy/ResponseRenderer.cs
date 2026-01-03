using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Part2.Strategy
{
    public class ResponseRenderer
    {
        public IGetResponse Strategy { get; set; }

        public void GetResponse(string responseContents)
        {
            Strategy.Render(responseContents);
        }
    }
}
