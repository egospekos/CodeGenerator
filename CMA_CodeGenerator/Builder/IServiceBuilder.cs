using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder
{
	public class IServiceBuilder
	{
		Dictionary<string, CodeCompileUnit> tableUnits;
		string folderPath;
		public IServiceBuilder(string path)
		{
			tableUnits = new Dictionary<string, CodeCompileUnit>();
			folderPath = path;
		}

		public void AddTable(DatabaseTable table)
		{
			CodeCompileUnit compileUnit = new CodeCompileUnit();

			CodeNamespace namespaceObj = new CodeNamespace("CMA.Business");
			namespaceObj.Imports.Add(new CodeNamespaceImport("System"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity.Web"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Collections.Generic"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Linq"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Security.Principal"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Text"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Threading.Tasks"));

			CodeTypeDeclaration classObj = new CodeTypeDeclaration($@"I{table.Name}Service");
			classObj.IsInterface = true;

			//public string add(Book obj);
			CodeMemberMethod addMethod = new CodeMemberMethod();
			addMethod.Attributes = MemberAttributes.Public;
			addMethod.Name = "Add";
			addMethod.ReturnType = new CodeTypeReference(typeof(System.String));
			addMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));
			classObj.Members.Add(addMethod);

			//public string Update(Book obj);
			CodeMemberMethod updateMethod = new CodeMemberMethod();
			updateMethod.Attributes = MemberAttributes.Public;
			updateMethod.Name = "Update";
			updateMethod.ReturnType = new CodeTypeReference(typeof(System.String));
			updateMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));
			classObj.Members.Add(updateMethod);

			//public string Delete(string id, int userId);
			CodeMemberMethod deleteMethod = new CodeMemberMethod();
			deleteMethod.Attributes = MemberAttributes.Public;
			deleteMethod.Name = "Delete";
			deleteMethod.ReturnType = new CodeTypeReference(typeof(System.String));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "id"));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "userId"));
			classObj.Members.Add(deleteMethod);

			//public Book Get(string id);
			CodeMemberMethod getMethod = new CodeMemberMethod();
			getMethod.Attributes = MemberAttributes.Public;
			getMethod.Name = "Get";
			getMethod.ReturnType = new CodeTypeReference($@"{table.Name}");
			getMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "id"));
			classObj.Members.Add(getMethod);

			//public IEnumerable<Book> GetAll();
			CodeMemberMethod getAllMethod = new CodeMemberMethod();
			getAllMethod.Attributes = MemberAttributes.Public;
			getAllMethod.Name = "GetAll";
			getAllMethod.ReturnType = new CodeTypeReference($@"IEnumerable<{table.Name}>");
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
				using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}I{tableUnit.Key}Service.cs"))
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
