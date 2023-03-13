using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder
{
	public class IRepositoryBuilder
	{
		Dictionary<string, CodeCompileUnit> tableUnits;
		string folderPath;
		public IRepositoryBuilder(string path)
		{
			tableUnits = new Dictionary<string, CodeCompileUnit>();
			folderPath = path;
		}

		public void AddTable(DatabaseTable table)
		{
			CodeCompileUnit compileUnit = new CodeCompileUnit();

			CodeNamespace namespaceObj = new CodeNamespace("CMA.Dao");
			namespaceObj.Imports.Add(new CodeNamespaceImport("System"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Collections.Generic"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Linq"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Text"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("System.Threading.Tasks"));

			CodeTypeDeclaration classObj = new CodeTypeDeclaration($@"I{table.Name}Repository");
			classObj.IsInterface = true;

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

			

			//public string Update(Book obj);
			

			//public string Delete(string id, int userId);
			

			//public Book Get(string id);
			

			//public IEnumerable<Book> GetAll();
			

			namespaceObj.Types.Add(classObj);
			compileUnit.Namespaces.Add(namespaceObj);
			tableUnits.Add(table.Name, compileUnit);
		}

		private CodeMemberMethod GenerateInsertListAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "InsertListAsync";
			method.ReturnType = new CodeTypeReference(typeof(int));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"IEnumerable<{tableName}>", $"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			return method;
		}

		private CodeMemberMethod GenerateInsertListMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "InsertList";
			method.ReturnType = new CodeTypeReference(typeof(int));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"IEnumerable<{tableName}>", $"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			return method;
		}

		private CodeMemberMethod GenerateGetAllAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "GetAllAsync";
			method.ReturnType = new CodeTypeReference($@"IEnumerable<{tableName}>");
			return method;
		}

		private CodeMemberMethod GenerateGetAllMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "GetAll";
			method.ReturnType = new CodeTypeReference($@"IEnumerable<{tableName}>");
			return method;
		}

		private CodeMemberMethod GenerateGetByIDAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "GetByIDAsync";
			method.ReturnType = new CodeTypeReference($@"{tableName}");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "id"));
			return method;
		}

		private CodeMemberMethod GenerateGetByIDMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "GetByID";
			method.ReturnType = new CodeTypeReference($@"{tableName}");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "id"));
			return method;
		}

		private CodeMemberMethod GenerateDeleteAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "DeleteAsync";
			method.ReturnType = new CodeTypeReference(typeof(System.String));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "id"));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "userId"));
			return method;
		}

		private CodeMemberMethod GenerateDeleteMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "Delete";
			method.ReturnType = new CodeTypeReference(typeof(System.String));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "id"));
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), "userId"));
			return method;
		}

		private CodeMemberMethod GenerateUpdateAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "UpdateAsync";
			method.ReturnType = new CodeTypeReference(typeof(System.String));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			return method;
		}

		private CodeMemberMethod GenerateUpdateMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "Update";
			method.ReturnType = new CodeTypeReference(typeof(System.String));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			return method;
		}

		private CodeMemberMethod GenerateInsertAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "InsertAsync";
			method.ReturnType = new CodeTypeReference(typeof(System.String));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			return method;
		}

		private CodeMemberMethod GenerateInsertMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "Insert";
			method.ReturnType = new CodeTypeReference(typeof(System.String));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			return method;
		}

		public void Build()
		{
			CodeDomProvider provider = CodeDomProvider.CreateProvider("CSharp");
			CodeGeneratorOptions options = new CodeGeneratorOptions();
			options.BracingStyle = "C";

			foreach (var tableUnit in tableUnits)
			{
				using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}I{tableUnit.Key}Repository.cs"))
				{
					provider.GenerateCodeFromCompileUnit(
						tableUnit.Value, sourceWriter, options);
				}
			}
		}

		private void AddToSolution()
		{
			throw new NotImplementedException();
		}
	}
}
