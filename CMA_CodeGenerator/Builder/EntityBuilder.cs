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
                //CodeMemberField property = new CodeMemberField();
                //property.Name = column.Name + " { get; set; }";
                //property.Attributes = MemberAttributes.Public | MemberAttributes.Final;
                //property.Type = new CodeTypeReference(TypeConvertHelper.ConvertFromSqlType(column.Type));

                // getter setter boş oluşturmak için field açılıp name içine string veriliyor.

                CodeMemberProperty property = new CodeMemberProperty();
                property.Attributes = MemberAttributes.Public | MemberAttributes.Final;
                property.Name = column.Name;
                property.HasGet = true;
                property.HasSet = true;
                property.Type = new CodeTypeReference(TypeConvertHelper.ConvertFromSqlType(column.Type)); // ?????????
                property.GetStatements.Add(new CodeMethodReturnStatement(
                    new CodeFieldReferenceExpression(
                    new CodeThisReferenceExpression(), column.Name)));
                property.SetStatements.Add(new CodeAssignStatement(
					    new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), column.Name)
					, new CodeArgumentReferenceExpression($@"value")));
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
    }
}
