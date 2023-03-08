using CMA_CodeGenerator;
using CMA_CodeGenerator.Builder;
using Microsoft.Build.Evaluation;
using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Intrinsics.X86;

public class Program
{
    public static void Main()
    {
        GenerateHeader();
        // string connectionString = "Server=DESKTOP-2SDD3C4;Database=CodeGenerator;Trusted_Connection=True;";
        List<DatabaseTable> Tables;
        while (true)
        {
            Console.WriteLine(Environment.NewLine+"Connection string:");
            //string connectionString = Console.ReadLine();
            string connectionString = "Server=DESKTOP-2SDD3C4;Database=CodeGenerator;Trusted_Connection=True;";
            if (!string.IsNullOrEmpty(connectionString))
            {
                if (CheckHelpCommands(connectionString)) continue;
                string connectionError;
                Tables = GetTables(connectionString,out connectionError);
                if (!string.IsNullOrEmpty(connectionError))
                {
                    Console.WriteLine("Connection string hatalı.");
                    Console.WriteLine(connectionError);
                    continue;
                }
            }
            else
            {
                Console.WriteLine("Geçerli connection string giriniz.");
                continue;
            }
            break;
        }
        Console.WriteLine("başarılı");
        BuilderBase bb = new BuilderBase();
        bb.AddEntity(Tables.ElementAt(3));
        bb.AddIRepository(Tables.ElementAt(3));
        bb.AddRepository(Tables.ElementAt(3));
        bb.AddService(Tables.ElementAt(3));
        bb.AddIService(Tables.ElementAt(3));
        bb.AddController(Tables.ElementAt(3));
        bb.AddView(Tables.ElementAt(3));
        bb.Build();
        //GenerateTableFiles(Tables.ElementAt(0));
        //GenerateTableFiles(Tables.ElementAt(1));
        
        
    }

    public static bool CheckHelpCommands(string command)
    {
        if (command.Equals("!help"))
        {
            Console.WriteLine(@"-----
> see : tabloların durumunu gösterir
> add : ekleme yapar 
-----");
            return true;
        }
        return false;
    }

    public static void GenerateTableFiles(DatabaseTable table)
    {
        GenerateEntityFile(table);
        
    }

    public static void GenerateEntityFile(DatabaseTable table)
    {
        CodeCompileUnit targetUnit = new CodeCompileUnit();

        CodeNamespace namespaceObj = new CodeNamespace("CMA.Entity");
        namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Core.Entity.Base"));
        namespaceObj.Imports.Add(new CodeNamespaceImport("System"));
        namespaceObj.Imports.Add(new CodeNamespaceImport("System.Collections.Generic"));
        namespaceObj.Imports.Add(new CodeNamespaceImport("System.Linq"));
        namespaceObj.Imports.Add(new CodeNamespaceImport("System.Text"));
        namespaceObj.Imports.Add(new CodeNamespaceImport("System.Threading.Tasks"));

        CodeTypeDeclaration classObj = new CodeTypeDeclaration(table.Name);
        classObj.IsClass = true;
        classObj.BaseTypes.Add("IEntity");
        classObj.TypeAttributes = TypeAttributes.Public;
        foreach (var column in table.Columns)
        {
            CodeMemberProperty property = new CodeMemberProperty();
            property.Attributes = MemberAttributes.Public;
            property.Name = column.Name;
            property.HasGet = true;
            property.Type = new CodeTypeReference(typeof(System.Double)); // ?????????
            property.GetStatements.Add(new CodeMethodReturnStatement(
                new CodeFieldReferenceExpression(
                new CodeThisReferenceExpression(), column.Name+"Value")));
            classObj.Members.Add(property);
        }

        namespaceObj.Types.Add(classObj);
        targetUnit.Namespaces.Add(namespaceObj);


        // file oluşturma kısmı
        CodeDomProvider provider = CodeDomProvider.CreateProvider("CSharp");
        CodeGeneratorOptions options = new CodeGeneratorOptions();
        options.BracingStyle = "C";
            //StreamWriter($@"C:\\Repos\\GENERATEDCLASSES\\{table.Name}.cs")
        using (StreamWriter sourceWriter = new StreamWriter($@"C:\Repos\codedomtest\codedomtest\\{table.Name}.cs"))
        {
            provider.GenerateCodeFromCompileUnit(
                targetUnit, sourceWriter, options);
        }

        // solution'a ekleme kısmı 
        string fullcsprojPath = @"C:\Repos\codedomtest\codedomtest\codedomtest";
        //Project p = new Microsoft.Build.Evaluation.Project(fullcsprojPath);
        //p.AddItem("Compile", $@"C:\Repos\codedomtest\codedomtest\\{table.Name}.cs");
        //p.Save();
    }

    //    public static bool CheckHelpCommands(string command)
    //    {
    //        string helpText = @"-----
    //- !seeTables : tabloların durumunu gösterir
    //- !add : 
    //-----";
    //        if (command[0].Equals("!"))
    //        {
    //            if (command.Equals("!help"))
    //            {
    //                Console.WriteLine(helpText);
    //            }
    //            return true;
    //        }
    //        if (command.Equals("!help"))
    //        {
    //            Console.WriteLine(helpText);
    //            return true;
    //        }
    //        return false;
    //    }



    public static void GenerateHeader()
    {
        Console.WriteLine(@"            ####################################
            ######                         #####
            ######          CMA ©          #####
            ######      Code Generator     #####
            ######      .NET CORE 6.0      #####
            ######                         #####
            ######         !help           #####
            ####################################");
    }

    public static List<DatabaseTable> GetTables(string connectionString,out string connectionError)
    {
        connectionError = "";
        List<DatabaseTable> Tables = new List<DatabaseTable>();
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DataTable tableSchema = connection.GetSchema("Tables");
                foreach (DataRow row in tableSchema.Rows)
                {
                    DatabaseTable table = new DatabaseTable((string)row["TABLE_NAME"]);
                    DataTable columnSchema = connection.GetSchema("Columns", new[] { null, null, table.Name });
                    foreach (DataRow col in columnSchema.Rows)
                    {
                        table.AddColumn((string)col["COLUMN_NAME"], (string)col["DATA_TYPE"]);
                    }
                    Tables.Add(table);
                }
                Debug.WriteLine("sad");
            }
        }
        catch(Exception ex)
        {
            connectionError = ex.Message;
        }
        return Tables;
        
        
    }
}