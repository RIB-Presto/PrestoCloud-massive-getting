using CommandLine;

namespace Presto.Cloud.Client.MassiveGetting;

class Program
{
  static void Main(string[] args)
  {
    var options = new CommandLineOptions();

    Parser.Default.ParseArguments<CommandLineOptions>(args).WithParsed<CommandLineOptions>(o => { options = o; });

    PrestoCommunication prestoCommunication = new PrestoCommunication(options);

    int nTickCountFirst = Environment.TickCount & Int32.MaxValue;

    prestoCommunication.CallsExecution();

    int nTickCountLast = Environment.TickCount & Int32.MaxValue;

    Console.WriteLine("Total TickCount: {0}", nTickCountLast-nTickCountFirst);      
    Console.WriteLine("Pulsa cualquier tecla para continuar...");
    Console.ReadKey();
  }
}
