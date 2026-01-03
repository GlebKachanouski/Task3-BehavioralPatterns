using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3_Part2.Command;
using Task3_Part2.Observer;
using Task3_Part2.Strategy;

namespace Task3_Part2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            var renderer = new ResponseRenderer();
            renderer.Strategy = new RawRenderStrategy();
            renderer.GetResponse("Sphere");

            renderer.Strategy = new JsonRenderStrategy();
            renderer.GetResponse("Sphere");
            Console.WriteLine();
            
            //2
            var editor = new ObjectEditor();
            editor.Attach(new Logger());
            editor.CreateObject("Cube");
            Console.WriteLine();

            //3
            ICommand createCommand = new CreateCommand("execute");
            var menuItem = new MenuItem(createCommand);
            menuItem.Click();

            Console.ReadKey();
        }
    }
}
