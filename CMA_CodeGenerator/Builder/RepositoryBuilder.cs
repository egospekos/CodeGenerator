using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder
{
    public class RepositoryBuilder
    {
        Dictionary<string, CodeCompileUnit> tableUnits;
        string folderPath;
        public RepositoryBuilder(string path)
        {
            tableUnits = new Dictionary<string, CodeCompileUnit>();
            folderPath = path;
        }
        public void AddTable(DatabaseTable table)
        {
            CodeCompileUnit compileUnit = new CodeCompileUnit();

            CodeNamespace namespaceObj = new CodeNamespace("CMA.Dao");
            namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Core.Dao.Base"));
            namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity"));
            namespaceObj.Imports.Add(new CodeNamespaceImport("Microsoft.Extensions.Configuration"));
            namespaceObj.Imports.Add(new CodeNamespaceImport("System"));
            namespaceObj.Imports.Add(new CodeNamespaceImport("System.Collections.Generic"));
            namespaceObj.Imports.Add(new CodeNamespaceImport("System.Linq"));
            namespaceObj.Imports.Add(new CodeNamespaceImport("System.Text"));
            namespaceObj.Imports.Add(new CodeNamespaceImport("System.Threading.Tasks"));

            CodeTypeDeclaration classObj = new CodeTypeDeclaration($@"{table.Name}Repository");
            classObj.IsClass = true;
            classObj.BaseTypes.Add($@"BaseRepository<{table.Name}>");
            classObj.BaseTypes.Add($@"I{table.Name}Repository");

			CodeConstructor constructor = new CodeConstructor();
			constructor.Attributes = MemberAttributes.Public;
			constructor.Parameters.Add(new CodeParameterDeclarationExpression($@"IConfiguration", $@"configuration"));
			constructor.Parameters.Add(new CodeParameterDeclarationExpression(typeof(string), $@"connectionStringName"));
            constructor.BaseConstructorArgs.Add(new CodeArgumentReferenceExpression("configuration"));
            constructor.BaseConstructorArgs.Add(new CodeArgumentReferenceExpression("connectionStringName"));
			classObj.Members.Add(constructor);

			CodeMemberMethod addMethod = new CodeMemberMethod();
            addMethod.Name = "Add";
			addMethod.Attributes = MemberAttributes.Public;
			addMethod.ReturnType = new CodeTypeReference(typeof(string));
			addMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"newObj"));
			classObj.Members.Add(addMethod);

			CodeMemberMethod updateMethod = new CodeMemberMethod();
			updateMethod.Name = "Update";
			updateMethod.Attributes = MemberAttributes.Public;
			updateMethod.ReturnType = new CodeTypeReference(typeof(string));
			updateMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"obj"));
			classObj.Members.Add(updateMethod);

			CodeMemberMethod deleteMethod = new CodeMemberMethod();
			deleteMethod.Name = "Delete";
			deleteMethod.Attributes = MemberAttributes.Public;
			deleteMethod.ReturnType = new CodeTypeReference(typeof(string));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"userId"));
			classObj.Members.Add(deleteMethod);

			CodeMemberMethod getMethod = new CodeMemberMethod();
			getMethod.Name = "Get";
			getMethod.Attributes = MemberAttributes.Public;
			getMethod.ReturnType = new CodeTypeReference($@"{table.Name}");
			getMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			classObj.Members.Add(getMethod);

			CodeMemberMethod getAllMethod = new CodeMemberMethod();
			getAllMethod.Name = "GetAll";
			getAllMethod.Attributes = MemberAttributes.Public;
			getAllMethod.ReturnType = new CodeTypeReference($@"IEnumerable<{table.Name}>");
			getAllMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			classObj.Members.Add(getAllMethod);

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
                using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}{tableUnit.Key}Repository.cs"))
                {
                    provider.GenerateCodeFromCompileUnit(
                        tableUnit.Value, sourceWriter, options);
                }
                //AddToSolution();
            }
        }

        private void AddToSolution()
        {
            throw new NotImplementedException();
        }
    }
}
