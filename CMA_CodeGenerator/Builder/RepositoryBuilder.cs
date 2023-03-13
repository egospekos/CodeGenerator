using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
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

			
			classObj.Members.Add(GenerateConstructorMethod());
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
		
		private CodeConstructor GenerateConstructorMethod()
		{
			CodeConstructor constructor = new CodeConstructor();
			constructor.Attributes = MemberAttributes.Public;
			constructor.Parameters.Add(new CodeParameterDeclarationExpression($@"IConfiguration", $@"configuration"));
			constructor.Parameters.Add(new CodeParameterDeclarationExpression(typeof(string), $@"connectionStringName = null"));
			constructor.BaseConstructorArgs.Add(new CodeArgumentReferenceExpression("configuration"));
			constructor.BaseConstructorArgs.Add(new CodeArgumentReferenceExpression("connectionStringName"));
			return constructor;
		}

		private CodeMemberMethod GenerateInsertMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "Insert";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));

			CodeMethodReturnStatement returnEmpty = new CodeMethodReturnStatement();
			returnEmpty.Expression = new CodePrimitiveExpression("");

			CodeMethodInvokeExpression baseInsert = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "Insert", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));

			CodeConditionStatement isErrorCondition = new CodeConditionStatement(
			baseInsert,
			new CodeStatement[] { returnEmpty }
			);
			method.Statements.Add(isErrorCondition);

			CodeMethodReturnStatement dbError = new CodeMethodReturnStatement();
			dbError.Expression = new CodePrimitiveExpression("DBAdd");
			method.Statements.Add(dbError);
			return method;
		}

		private CodeMemberMethod GenerateInsertAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));

			CodeMethodReturnStatement returnEmpty = new CodeMethodReturnStatement();
			returnEmpty.Expression = new CodePrimitiveExpression("");

			CodeMethodInvokeExpression baseInsertAsync = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "InsertAsync", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));

			CodeConditionStatement isErrorCondition = new CodeConditionStatement(
			baseInsertAsync,
			new CodeStatement[] { returnEmpty }
			);
			method.Statements.Add(isErrorCondition);

			CodeMethodReturnStatement dbError = new CodeMethodReturnStatement();
			dbError.Expression = new CodePrimitiveExpression("DBAdd");
			method.Statements.Add(dbError);
			return method;
		}

		private CodeMemberMethod GenerateUpdateMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "Update";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeMethodInvokeExpression baseUpdate = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "Update", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			
			CodeMethodReturnStatement returnEmpty = new CodeMethodReturnStatement();
			returnEmpty.Expression = new CodePrimitiveExpression("");

			CodeConditionStatement isErrorCondition = new CodeConditionStatement(
			baseUpdate,
			new CodeStatement[] { returnEmpty }
			);
			method.Statements.Add(isErrorCondition);
			CodeMethodReturnStatement dbError = new CodeMethodReturnStatement();
			dbError.Expression = new CodePrimitiveExpression("DBUpdate");
			method.Statements.Add(dbError);
			return method;
		}

		private CodeMemberMethod GenerateUpdateAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "UpdateAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(string));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeMethodInvokeExpression baseUpdateAsync = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "UpdateAsync", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));

			CodeMethodReturnStatement returnEmpty = new CodeMethodReturnStatement();
			returnEmpty.Expression = new CodePrimitiveExpression("");

			CodeConditionStatement isErrorCondition = new CodeConditionStatement(
			baseUpdateAsync,
			new CodeStatement[] { returnEmpty }
			);
			method.Statements.Add(isErrorCondition);
			CodeMethodReturnStatement dbError = new CodeMethodReturnStatement();
			dbError.Expression = new CodePrimitiveExpression("DBUpdate");
			method.Statements.Add(dbError);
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
			CodeMethodInvokeExpression baseDelete = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "Delete", new CodeArgumentReferenceExpression("id"));

			CodeMethodReturnStatement returnEmpty = new CodeMethodReturnStatement();
			returnEmpty.Expression = new CodePrimitiveExpression("");

			CodeConditionStatement isErrorCondition = new CodeConditionStatement(
			baseDelete,
			new CodeStatement[] { returnEmpty }
			);
			method.Statements.Add(isErrorCondition);
			CodeMethodReturnStatement dbError = new CodeMethodReturnStatement();
			dbError.Expression = new CodePrimitiveExpression("DBDelete");
			method.Statements.Add(dbError);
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
			CodeMethodInvokeExpression baseDeleteAsync = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "DeleteAsync", new CodeArgumentReferenceExpression("id"));

			CodeMethodReturnStatement returnEmpty = new CodeMethodReturnStatement();
			returnEmpty.Expression = new CodePrimitiveExpression("");

			CodeConditionStatement isErrorCondition = new CodeConditionStatement(
			baseDeleteAsync,
			new CodeStatement[] { returnEmpty }
			);
			method.Statements.Add(isErrorCondition);
			CodeMethodReturnStatement dbError = new CodeMethodReturnStatement();
			dbError.Expression = new CodePrimitiveExpression("DBDelete");
			method.Statements.Add(dbError);
			return method;
		}

		private CodeMemberMethod GenerateGetByIDMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetByID";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"{tableName}");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));

			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseGet = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "GetByID", new CodeArgumentReferenceExpression("id"));
			returnStatement.Expression = baseGet;
			method.Statements.Add(returnStatement);
			return method;
		}

		private CodeMemberMethod GenerateGetByIDAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetByIDAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"{tableName}");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));

			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseGetAsync = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "GetByIDAsync", new CodeArgumentReferenceExpression("id"));
			returnStatement.Expression = baseGetAsync;
			method.Statements.Add(returnStatement);
			return method;
		}

		private CodeMemberMethod GenerateGetAllMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetAll";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"IEnumerable<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseGetAll = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "GetAll");
			returnStatement.Expression = baseGetAll;
			method.Statements.Add(returnStatement);
			return method;
		}

		private CodeMemberMethod GenerateGetAllAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetAllAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"IEnumerable<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseGetAllAsync = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "GetAllAsync");
			returnStatement.Expression = baseGetAllAsync;
			method.Statements.Add(returnStatement);
			return method;
		}

		private CodeMemberMethod GenerateInsertListMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertList";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(int));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"IEnumerable<{tableName}>", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseInsertList = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "InsertList", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			returnStatement.Expression = baseInsertList;
			method.Statements.Add(returnStatement);
			return method;
		}

		private CodeMemberMethod GenerateInsertListAsyncMethod(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertListAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference(typeof(int));
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"IEnumerable<{tableName}>", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseInsertListAsync = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "InsertListAsync", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(tableName)}List"));
			returnStatement.Expression = baseInsertListAsync;
			method.Statements.Add(returnStatement);
			return method;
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
