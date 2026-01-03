using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Part2.Command
{
    public class CreateCommand : ICommand
    {
        private readonly string _commandName;

        public CreateCommand(string commandName)
        {
            _commandName = commandName;
        }

        public void Execute()
        {
            Console.WriteLine("Command " + _commandName +" executed");
        }
    }
}
