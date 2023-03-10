using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CMA_CodeGenerator.Builder
{
	public class ServiceBuilder
	{
		Dictionary<string, CodeCompileUnit> tableUnits;
		string folderPath;
		public ServiceBuilder(string path)
		{
			tableUnits = new Dictionary<string, CodeCompileUnit>();
			folderPath = path;
		}

		public void AddTable(DatabaseTable table)
		{
			CodeCompileUnit compileUnit = new CodeCompileUnit();

			CodeNamespace namespaceObj = new CodeNamespace("CMA.Business");
			namespaceObj.Imports.Add(new CodeNamespaceImport("System"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Dao"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Dao.Authorization"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity.Identity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity.Web"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("Microsoft.AspNetCore.Identity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Collections.Generic"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Linq"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Security.Claims"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Security.Principal"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Text"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Threading.Tasks"));

			CodeTypeDeclaration classObj = new CodeTypeDeclaration($@"{table.Name}Service");
			classObj.IsClass = true;
			classObj.BaseTypes.Add($@"I{table.Name}Service");
			classObj.BaseTypes.Add($@"BaseBusiness<{table.Name}>");

			CodeMemberField serviceInterfaceInjection = new CodeMemberField();
			serviceInterfaceInjection.Attributes = MemberAttributes.Public;
			serviceInterfaceInjection.Name = @$"_{TypeConvertHelper.FirstCharToLowerCase(table.Name)}Repository";
			serviceInterfaceInjection.Type = new CodeTypeReference(@$"I{table.Name}Repository");
			classObj.Members.Add(serviceInterfaceInjection);

			CodeConstructor constructor = new CodeConstructor();
			constructor.Attributes = MemberAttributes.Public;
			constructor.Parameters.Add(new CodeParameterDeclarationExpression($@"I{table.Name}Repository", $@"{table.Name}Repository"));

			constructor.Statements.Add(new CodeAssignStatement(
					new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(table.Name)}Repository")
					, new CodeArgumentReferenceExpression($@"{table.Name}Repository"))
				);
			classObj.Members.Add(constructor);


			CodeMemberMethod addMethod = new CodeMemberMethod();
			addMethod.Name = "Add";
			addMethod.Attributes = MemberAttributes.Public;
			addMethod.ReturnType = new CodeTypeReference(typeof(string));
			addMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));
			CodeMethodReturnStatement addReturnStatement = new CodeMethodReturnStatement();
			addReturnStatement.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(table.Name)}Repository")
				, "Add"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}")
			);
			addMethod.Statements.Add(addReturnStatement);
			classObj.Members.Add(addMethod);

			CodeMemberMethod updateMethod = new CodeMemberMethod();
			updateMethod.Name = "Update";
			updateMethod.Attributes = MemberAttributes.Public;
			updateMethod.ReturnType = new CodeTypeReference(typeof(string));
			updateMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));
			CodeMethodReturnStatement updateReturnStatement = new CodeMethodReturnStatement();
			updateReturnStatement.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(table.Name)}Repository")
				, "Update"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}")
			);
			updateMethod.Statements.Add(updateReturnStatement);
			classObj.Members.Add(updateMethod);




			CodeMemberMethod deleteMethod = new CodeMemberMethod();
			deleteMethod.Name = "Delete";
			deleteMethod.Attributes = MemberAttributes.Public;
			deleteMethod.ReturnType = new CodeTypeReference(typeof(string));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"userId"));
			CodeMethodReturnStatement deleteReturnStatement = new CodeMethodReturnStatement();
			deleteReturnStatement.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(table.Name)}Repository")
				, "Delete"
				, new CodeArgumentReferenceExpression("id")
				, new CodeArgumentReferenceExpression("userId")
			);
			deleteMethod.Statements.Add(deleteReturnStatement);
			classObj.Members.Add(deleteMethod);

			CodeMemberMethod getMethod = new CodeMemberMethod();
			getMethod.Name = "Get";
			getMethod.Attributes = MemberAttributes.Public;
			getMethod.ReturnType = new CodeTypeReference($@"{table.Name}");
			getMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			CodeMethodReturnStatement getReturnStatement = new CodeMethodReturnStatement();
			getReturnStatement.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(table.Name)}Repository")
				, "Get"
				, new CodeArgumentReferenceExpression("id")
			);
			getMethod.Statements.Add(getReturnStatement);
			classObj.Members.Add(getMethod);

			CodeMemberMethod getAllMethod = new CodeMemberMethod();
			getAllMethod.Name = "GetAll";
			getAllMethod.Attributes = MemberAttributes.Public;
			getAllMethod.ReturnType = new CodeTypeReference($@"IEnumerable<{table.Name}>");
			CodeMethodReturnStatement getAllReturnStatement = new CodeMethodReturnStatement();
			getAllReturnStatement.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(table.Name)}Repository")
				, "GetAll"
			);
			getAllMethod.Statements.Add(getAllReturnStatement);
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
				using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}{tableUnit.Key}Service.cs"))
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
