using Presto.Cloud.ApiClient;
using Presto.Cloud.JsonModel;
using System;
using System.Reflection;

namespace Presto.Cloud.Client.MassiveGetting;

internal class PrestoCommunication
{
  private const int MaxComInsertions = 1000;

  CommandLineOptions? m_Options = null;

  public PrestoCommunication(CommandLineOptions options)
  {
    m_Options = options;
  }

  public void CallsExecution()
  {
    string strMethodName = MethodBase.GetCurrentMethod()!.Name;
    string strError = "";
      
    Utils.PrintInfoFormated(strMethodName);
      
    string timeStamp = DateTime.Now.Ticks.ToString();
    string? strProjectName = m_Options!.Project;

    if (strProjectName == null)
    {
      strError += "Se necesita una obra";

      Utils.PrintErrorFormated(strMethodName, strError);

      return;
    }

    PrestoClientApiUser user = new PrestoClientApiUser(m_Options!.Server);

    ResponseValue responseValue = user.Login(m_Options.User, m_Options.Password, m_Options.ServerInstance);

    if (responseValue == ResponseValue.Ok)
    {
      PrestoClientApiProject project = new PrestoClientApiProject(user);

      responseValue = project.Open(strProjectName);

      if (responseValue == ResponseValue.Ok)
      {    
       PrestoClientApiDataBaseOp dbOp = new PrestoClientApiDataBaseOp(project);

        DataBaseOpGetRecord dbOpGetRecord = new DataBaseOpGetRecord("Conceptos");

        dbOpGetRecord.SetFieldRow(new DataBaseOpField("Código"));
        dbOpGetRecord.SetFieldRow(new DataBaseOpField("Resumen"));
        dbOpGetRecord.SetFieldRow(new DataBaseOpField("Nat"));

        GetRecordResponse responseRecord = dbOp.GetRecord(dbOpGetRecord);

        var fieldIndex = new Dictionary<string, int>();

        for (int i = 0; i < responseRecord.fields.Count; i++)
        {
          var name = responseRecord.fields[i].name;

          if (!string.IsNullOrEmpty(name))
            fieldIndex[name] = i;
        }

        string code;
        string description;
        string nat;

        string info;

        foreach (var row in responseRecord.val)
        {
          if (row == null || row.row == null)
            continue;

          code        = GetValue(fieldIndex, row, "Código");
          description = GetValue(fieldIndex, row, "Resumen");
          nat         = GetValue(fieldIndex, row, "Nat");

          Console.WriteLine("{0,-20}\t{1}\t{2}", code, nat, description);          
        }

        PrestoClientApiDataBaseOp dataBaseOp = new PrestoClientApiDataBaseOp(project);

        DataBaseOpInsert dataBaseOpInsert = new DataBaseOpInsert("Conceptos");

        for (int i = 0; i < MaxComInsertions; i++)
        {
          DataBaseOpInsertRow dataBaseOpInsertRow = new DataBaseOpInsertRow();
                             
          dataBaseOpInsertRow.AddFieldValue(new DataBaseOpFieldValue("Código" , "Code " + i));
          dataBaseOpInsertRow.AddFieldValue(new DataBaseOpFieldValue("Resumen", "Resumen " + i));
          dataBaseOpInsertRow.AddFieldValue(new DataBaseOpFieldValue("Nat"    , 5));

          dataBaseOpInsert.SetRow(dataBaseOpInsertRow);
        }  
          
        dataBaseOp.InsertRecord(dataBaseOpInsert);

        project.Close();
      }   
      else
      {
        strError = "Project Open Error -> " + project.m_strJsonResponse;
      }          

      user.Logout();
    }
    else
    {
      strError = "Login Error -> " + user.m_strJsonResponse;
    }

    Utils.PrintErrorFormated(strMethodName, strError);
  }     
  
  private string GetValue(Dictionary<string, int> fieldIndex, GetRecordRow row, string fieldName)
  {
    if (fieldIndex.ContainsKey(fieldName) == false)
      return null;

    var index = fieldIndex[fieldName];

    if (row.row == null || index >= row.row.Count)
      return null;

    return row.row[index]?.data;
  }
}
