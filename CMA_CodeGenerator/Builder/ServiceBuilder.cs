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

			classObj.Members.Add(GenerateConstructorMethod(table.Name));
			classObj.Members.Add(GenerateInsertMethod(table.Name));
			classObj.Members.Add(GenerateInsertAsyncMethod(table.Name));
			classObj.Members.Add(GenerateUpdateMethod(table.Name));
			classObj.Members.Add(GenerateUpdateAsyncMethod(table.Name));
			classObj.Members.Add(GenerateDeleteMethod(table.Name));
			classObj.Members.Add(GenerateDeleteAsyncMethod(table.Name));
			classObj.Members.Add(GenerateGetByIDMethod(table.Name));
			classObj.Members.Add(GenerateGetByIDAsyncMethod(table.Name));
			classObj.Members.Add(GenerateGetAllMethod(table.Name));
			classObj.Members.Add(GenerateGetAllAsyncMethod(table.Name));
			classObj.Members.Add(GenerateInsertListMethod(table.Name));
			classObj.Members.Add(GenerateInsertListAsyncMethod(table.Name));

			namespaceObj.Types.Add(classObj);
			compileUnit.Namespaces.Add(namespaceObj);
			tableUnits.Add(table.Name, compileUnit);
		}

		private CodeMemberMethod GenerateInsertListAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertListAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"IEnumerable<{tableName}>", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}RepositoryList")
				, "InsertListAsync"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateInsertListMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertList";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"IEnumerable<{tableName}>", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}RepositoryList")
				, "InsertList"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateGetAllAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetAllAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"IEnumerable<{tableName}>");
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "GetAllAsync"
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateGetAllMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetAll";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"IEnumerable<{tableName}>");
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "GetAll"
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateGetByIDAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetByIDAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"{tableName}");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "GetByIDAsync"
				, new CodeArgumentReferenceExpression("id")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateGetByIDMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetByID";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"{tableName}");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "GetByID"
				, new CodeArgumentReferenceExpression("id")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateDeleteAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "DeleteAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"userId"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "DeleteAsync"
				, new CodeArgumentReferenceExpression("id")
				, new CodeArgumentReferenceExpression("userId")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateDeleteMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "Delete";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"userId"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "Delete"
				, new CodeArgumentReferenceExpression("id")
				, new CodeArgumentReferenceExpression("userId")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateUpdateAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "UpdateAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "UpdateAsync"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateUpdateMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "Update";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "Update"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateInsertAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "InsertAsync"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateInsertMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "Insert";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			returnState.Expression = new CodeMethodInvokeExpression(
				new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
				, "Insert"
				, new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}")
			);
			method.Statements.Add(returnState);
			return method;
		}

		private CodeConstructor GenerateConstructorMethod(string tableName)
		{
			CodeConstructor constructor = new CodeConstructor();
			constructor.Attributes = MemberAttributes.Public;
			constructor.Parameters.Add(new CodeParameterDeclarationExpression($@"I{tableName}Repository", $@"{tableName}Repository"));

			constructor.Statements.Add(new CodeAssignStatement(
					new CodeFieldReferenceExpression(null, $@"_{TypeConvertHelper.FirstCharToLowerCase(tableName)}Repository")
					, new CodeArgumentReferenceExpression($@"{tableName}Repository"))
				);
			return constructor;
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
