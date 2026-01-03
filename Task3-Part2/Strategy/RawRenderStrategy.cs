using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Part2.Strategy
{
    public class RawRenderStrategy : IGetResponse
    {
        public void Render(string responseContents)
        {
            Console.WriteLine($"Raw output: {responseContents}");
        }
    }
}
