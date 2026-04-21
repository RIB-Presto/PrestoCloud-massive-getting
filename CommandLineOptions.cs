using CommandLine;

namespace Presto.Cloud.Client.MassiveGetting;

public class CommandLineOptions
{
  [Option('u', "user", Required = false, HelpText = "Usuario de Presto Cloud")]
  public string? User { get; set; }
  
  [Option('p', "password", Required = false, HelpText = "Password de Presto Cloud")]
  public string? Password { get; set; }
  
  [Option('s', "server", Required = false, HelpText = "Url de WebApi")]
  public string? Server { get; set; }
  
  [Option('i', "instance", Required = false, HelpText = "Instancia de Presto Cloud")]
  public string? ServerInstance { get; set; }
  
  [Option('j', "project", Required = false, HelpText = "Nombre de la obra")]
  public string? Project { get; set; }         
}
