namespace Presto.Cloud.Client.MassiveGetting;

public class Utils
{
  public static void PrintJsonResponse(string strMethod, string strJson)
  {
    Console.WriteLine($"{strMethod}:" + Environment.NewLine);
    Console.WriteLine(strJson         + Environment.NewLine);
  }    
  
  public static void PrintInfoFormated(string strInfo)
  {
    Console.WriteLine(strInfo); 
  } 
  
  public static bool PrintErrorFormated(string strMethod, string strError)
  {
    bool bRetPrinted = false;

    if (strError.Length > 0) 
    {
      Console.WriteLine("****************************************************");
      Console.WriteLine("\t\t" + strMethod); 
      Console.WriteLine("****************************************************");
      Console.WriteLine(strError); 
      Console.WriteLine("****************************************************");

      bRetPrinted = true;
    }

    return bRetPrinted;
  }
}
