using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder
{
    public class EntityBuilder
    {
        Dictionary<string,CodeCompileUnit> tableUnits;
        string folderPath;
        public EntityBuilder(string path)
        {
            tableUnits = new Dictionary<string,CodeCompileUnit>();
            //entityFolderPath = @"C:\Repos\codedomtest\codedomtest\\";
            folderPath = path;
        }

        public void AddTable(DatabaseTable table)
        {
            CodeCompileUnit compileUnit = new CodeCompileUnit();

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
                CodeMemberField property = new CodeMemberField();
                property.Name = column.Name + " { get; set; }";
                property.Attributes = MemberAttributes.Public | MemberAttributes.Final;
                property.Type = new CodeTypeReference(GetPropertyType(column.Type));

                // getter setter boş oluşturmak için field açılıp name içine string veriliyor.

                //CodeMemberProperty property = new CodeMemberProperty();
                //property.Attributes = MemberAttributes.Public | MemberAttributes.Final;
                //property.Name = column.Name;
                //property.HasGet = true;
                //property.HasSet = true;
                //property.Type = new CodeTypeReference(GetPropertyType(column.Type)); // ?????????
                //property.GetStatements.Add(new CodeMethodReturnStatement(
                //    new CodeFieldReferenceExpression(
                //    new CodeThisReferenceExpression(), column.Name + "Value")));
                classObj.Members.Add(property);
            }

            namespaceObj.Types.Add(classObj);
            compileUnit.Namespaces.Add(namespaceObj);
            tableUnits.Add(table.Name, compileUnit);
        }

        public void Build()
        {
            CodeDomProvider provider = CodeDomProvider.CreateProvider("CSharp");
            CodeGeneratorOptions options = new CodeGeneratorOptions();
            options.BracingStyle = "C";

            foreach (var tableUnit in tableUnits)
            {
                using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}{tableUnit.Key}.cs"))
                {
                    provider.GenerateCodeFromCompileUnit(
                        tableUnit.Value, sourceWriter, options);
                }
                //AddToSolution();
            }
            //StreamWriter($@"C:\\Repos\\GENERATEDCLASSES\\{table.Name}.cs")

        }

        private void AddToSolution()
        {
            throw new NotImplementedException();
        }

        private System.Type GetPropertyType(string type)
        {
            if(type.Equals("nvarchar") || type.Equals("varchar"))
                return typeof(System.String);
            else if (type.Equals("int"))
                return typeof(System.Int32);
            else if (type.Equals("datetime"))
                return typeof(System.DateTime);

            else if (type.Equals("bigint"))
                return typeof(System.DateTime);

            else if (type.Equals("smallint"))
                return typeof(System.DateTime);

            else if (type.Equals("tinyint"))
                return typeof(System.DateTime);

            else if (type.Equals("bit"))
                return typeof(System.DateTime);

            else if (type.Equals("decimal"))
                return typeof(System.DateTime);

            else if (type.Equals("numeric"))
                return typeof(System.DateTime);

            else if (type.Equals("money"))
                return typeof(System.DateTime);

            else if (type.Equals("smallmoney"))
                return typeof(System.DateTime);

            else if (type.Equals("float"))
                return typeof(System.DateTime);

            else if (type.Equals("real"))
                return typeof(System.DateTime);

            else if (type.Equals("binary"))
                return typeof(System.DateTime);

            else if (type.Equals("smalldatetime"))
                return typeof(System.DateTime);

            else if (type.Equals("char"))
                return typeof(System.DateTime);

            else if (type.Equals("text"))
                return typeof(System.DateTime);

            else if (type.Equals("nchar"))
                return typeof(System.DateTime);

            else if (type.Equals("ntext"))
                return typeof(System.DateTime);

            else if (type.Equals("varbinary"))
                return typeof(System.DateTime);

            else if (type.Equals("varbinary"))
                return typeof(System.DateTime);

            else if (type.Equals("image"))
                return typeof(System.DateTime);

            else if (type.Equals("cursor"))
                return typeof(System.DateTime);

            else if (type.Equals("sql_variant"))
                return typeof(System.DateTime);

            else if (type.Equals("table"))
                return typeof(System.DateTime);

            else if (type.Equals("timestamp"))
                return typeof(System.DateTime);

            else if (type.Equals("uniqueidentifier"))
                return typeof(System.DateTime);
            //System.DateTime
            return null;
        }
    }
}
