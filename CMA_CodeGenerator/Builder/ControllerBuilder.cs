using System.CodeDom;
using System.CodeDom.Compiler;

namespace CMA_CodeGenerator.Builder
{
	public class ControllerBuilder: IStructuralBuilder
	{
		Dictionary<string, CodeCompileUnit> tableUnits;
		string folderPath;
		public ControllerBuilder(string path)
		{
			tableUnits = new Dictionary<string, CodeCompileUnit>();
			folderPath = path;
		}

		public void AddTable(DatabaseTable table)
		{
			CodeCompileUnit compileUnit = new CodeCompileUnit();

			CodeNamespace namespaceObj = new CodeNamespace("CMA.Web.Controllers");
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Business.Abstract"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Core.Entity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Core.Web.Controller"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("Microsoft.AspNetCore.Mvc"));

			CodeTypeDeclaration classObj = new CodeTypeDeclaration($@"{table.Name}Controller");
			classObj.IsClass = true;
			classObj.BaseTypes.Add("WebBaseController");

			//service field
			CodeMemberField serviceInjectionField = new CodeMemberField();
			serviceInjectionField.Attributes = MemberAttributes.Public;
			serviceInjectionField.Name = @$"_{table.Name}Service";
			serviceInjectionField.Type = new CodeTypeReference(@$"I{table.Name}Service");
			classObj.Members.Add(serviceInjectionField);

			// ADD ACTION
			classObj.Members.Add(GenerateConstructorAction(table.Name));
			classObj.Members.Add(GenerateIndexAction());
			classObj.Members.Add(GenerateInsertAction(table.Name));
			classObj.Members.Add(GenerateInsertAsyncAction(table.Name));
			classObj.Members.Add(GenerateUpdateAction(table.Name));
			classObj.Members.Add(GenerateUpdateAsyncAction(table.Name));
			classObj.Members.Add(GenerateDeleteAction(table.Name));
			classObj.Members.Add(GenerateDeleteAsyncAction(table.Name));
			classObj.Members.Add(GenerateGetByIDAction(table.Name));
			classObj.Members.Add(GenerateGetByIDAsyncAction(table.Name));
			classObj.Members.Add(GenerateGetAllAction(table.Name));
			classObj.Members.Add(GenerateGetAllAsyncAction(table.Name));
			classObj.Members.Add(GenerateInsertListAction(table.Name));
			classObj.Members.Add(GenerateInsertListAsyncAction(table.Name));


			namespaceObj.Types.Add(classObj);
			compileUnit.Namespaces.Add(namespaceObj);
			tableUnits.Add(table.Name, compileUnit);
		}

		private CodeMemberMethod GenerateInsertListAsyncAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertListAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			return method;
		}

		private CodeMemberMethod GenerateInsertListAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "InsertList";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			return method;
		}

		private CodeMemberMethod GenerateGetAllAsyncAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetAllAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<IEnumerable<{tableName}>>");

			CodeVariableDeclarationStatement dataDeclarationGetAll = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "GetAllAsync")
			);
			method.Statements.Add(dataDeclarationGetAll);

			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression responseSuccess = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<IEnumerable<{tableName}>>"), "Success"),
				new CodeArgumentReferenceExpression("data")
				);
			returnState.Expression = responseSuccess;
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateGetByIDAsyncAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetByIDAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));

			CodeVariableDeclarationStatement dataDeclarationGet = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "GetByIDAsync", new CodeArgumentReferenceExpression("id")
			));
			method.Statements.Add(dataDeclarationGet);

			CodeMethodReturnStatement returnData = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression responseSuccess = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeArgumentReferenceExpression("data")
				);
			returnData.Expression = responseSuccess;
			method.Statements.Add(returnData);
			return method;
		}

		private CodeMemberMethod GenerateDeleteAsyncAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "DeleteAsync";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			CodeVariableDeclarationStatement dataDeclaration = new CodeVariableDeclarationStatement(
					typeof(string),
					"error",
					new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "DeleteAsync"
					, new CodeArgumentReferenceExpression("id")
					, new CodeMethodInvokeExpression(null, "GetUserId")
				)
			);
			method.Statements.Add(dataDeclaration);

			CodeMethodReturnStatement deleteErrorReturnStateFailed = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression mvcResponseNoDataFailed = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Fail"),
				new CodeArgumentReferenceExpression("error")
				);
			deleteErrorReturnStateFailed.Expression = mvcResponseNoDataFailed;

			CodeMethodReturnStatement returnError = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression serviceObjFalseCreateExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Fail"),
				new CodeArgumentReferenceExpression("error")
				);
			returnError.Expression = serviceObjFalseCreateExp;

			CodeConditionStatement errorNullStatement = new CodeConditionStatement(
			new CodeMethodInvokeExpression(new CodeSnippetExpression("string"), "IsNullOrEmpty", new CodeArgumentReferenceExpression("error")),
			new CodeStatement[] { returnError }
			);
			method.Statements.Add(errorNullStatement);

			CodeMethodReturnStatement returnSuccess = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression mvcSuccess = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeSnippetExpression("null")
				);
			returnSuccess.Expression = mvcSuccess;
			method.Statements.Add(returnSuccess);
			return method;
		}

		private CodeMemberMethod GenerateUpdateAsyncAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "UpdateAsync";
			method.Attributes = MemberAttributes.Public;
			method.CustomAttributes.Add(new CodeAttributeDeclaration(new CodeTypeReference("HttpPost")));
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeFieldReferenceExpression paramObjRef = new CodeFieldReferenceExpression(null, $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}");

			CodeVariableDeclarationStatement updateDataDeclaration = new CodeVariableDeclarationStatement(
				typeof(string),
				"error",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "UpdateAsync", paramObjRef));
			method.Statements.Add(updateDataDeclaration);

			CodeMethodReturnStatement returnFailState = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression serviceFalseExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Fail"),
				new CodeArgumentReferenceExpression("error")
				);
			returnFailState.Expression = serviceFalseExp;

			CodeConditionStatement errorNullStatement = new CodeConditionStatement(
			new CodeMethodInvokeExpression(new CodeSnippetExpression("string"), "IsNullOrEmpty", new CodeArgumentReferenceExpression("error")), // string başına @ekliyor
			new CodeStatement[] { returnFailState }
			//new CodeStatement[] { new CodeCommentStatement("Else block. If condition is false, execute these statements.") }
			);
			method.Statements.Add(errorNullStatement);

			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression serviceExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeSnippetExpression("null")
				);
			returnState.Expression = serviceExp;
			method.Statements.Add(returnState);
			return method;
		}

		private CodeMemberMethod GenerateInsertAsyncAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();

			method.Name = "InsertAsync";
			method.Attributes = MemberAttributes.Public;
			method.CustomAttributes.Add(new CodeAttributeDeclaration(new CodeTypeReference("HttpPost")));
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeFieldReferenceExpression paramNewObjRef = new CodeFieldReferenceExpression(null, $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}");


			CodeVariableDeclarationStatement dataDeclaration = new CodeVariableDeclarationStatement(
				typeof(string),
				"error",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "InsertAsync", paramNewObjRef));
			method.Statements.Add(dataDeclaration);


			CodeMethodReturnStatement returnFail = new CodeMethodReturnStatement();

			CodeMethodInvokeExpression serviceExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Fail"),
				new CodeArgumentReferenceExpression("error")
				);

			returnFail.Expression = serviceExp;

			CodeConditionStatement errorNullStatement = new CodeConditionStatement(
			new CodeMethodInvokeExpression(new CodeSnippetExpression("string"), "IsNullOrEmpty", new CodeArgumentReferenceExpression("error")), // string başına @ekliyor
			new CodeStatement[] { returnFail }
			//new CodeStatement[] { new CodeCommentStatement("Else block. If condition is false, execute these statements.") }
			);
			method.Statements.Add(errorNullStatement);


			CodeMethodReturnStatement returnSuccess = new CodeMethodReturnStatement();

			CodeMethodInvokeExpression returnExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeSnippetExpression("null")
				);

			returnSuccess.Expression = returnExp;

			method.Statements.Add(returnSuccess);
			return method;
		}

		private CodeMemberMethod GenerateIndexAction()
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Attributes = MemberAttributes.Public;
			method.Name = "Index";
			method.ReturnType = new CodeTypeReference("IActionResult");
			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			returnStatement.Expression = new CodeMethodInvokeExpression(null, "View");
			method.Statements.Add(returnStatement);
			return method;
		}

		private CodeConstructor GenerateConstructorAction(string tableName)
		{
			CodeConstructor constructor = new CodeConstructor();
			constructor.Attributes = MemberAttributes.Public;
			constructor.Parameters.Add(new CodeParameterDeclarationExpression($@"I{tableName}Service", $@"{tableName}Service"));


			CodeFieldReferenceExpression thisServiceReferance = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), $@"_{tableName}Service");
			constructor.Statements.Add(new CodeAssignStatement(
					thisServiceReferance
					, new CodeArgumentReferenceExpression($@"{tableName}Service"))
				);
			return constructor;
		}

		public CodeMemberMethod GenerateInsertAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();

			method.Name = "Insert";
			method.Attributes = MemberAttributes.Public;
			method.CustomAttributes.Add(new CodeAttributeDeclaration(new CodeTypeReference("HttpPost")));
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeFieldReferenceExpression paramNewObjRef = new CodeFieldReferenceExpression(null, $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}");
			

			CodeVariableDeclarationStatement dataDeclaration = new CodeVariableDeclarationStatement(
				typeof(string),
				"error",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "Insert", paramNewObjRef));
			method.Statements.Add(dataDeclaration);


			CodeMethodReturnStatement returnFail = new CodeMethodReturnStatement();

			CodeMethodInvokeExpression serviceExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"),"Fail"),
				new CodeArgumentReferenceExpression("error")
				);

			returnFail.Expression = serviceExp;

			CodeConditionStatement errorNullStatement = new CodeConditionStatement(
			new CodeMethodInvokeExpression(new CodeSnippetExpression("string"), "IsNullOrEmpty", new CodeArgumentReferenceExpression("error")), // string başına @ekliyor
			new CodeStatement[] { returnFail }
			//new CodeStatement[] { new CodeCommentStatement("Else block. If condition is false, execute these statements.") }
			);
			method.Statements.Add(errorNullStatement);


			CodeMethodReturnStatement returnSuccess = new CodeMethodReturnStatement();

			CodeMethodInvokeExpression returnExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeSnippetExpression("null")
				);

			returnSuccess.Expression = returnExp;

			method.Statements.Add(returnSuccess);
			return method;
		}

		public CodeMemberMethod GenerateUpdateAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "Update";
			method.Attributes = MemberAttributes.Public;
			method.CustomAttributes.Add(new CodeAttributeDeclaration(new CodeTypeReference("HttpPost")));
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression($@"{tableName}", $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}"));
			CodeFieldReferenceExpression paramObjRef = new CodeFieldReferenceExpression(null, $@"{TypeConvertHelper.FirstCharToLowerCase(tableName)}");
		
			CodeVariableDeclarationStatement updateDataDeclaration = new CodeVariableDeclarationStatement(
				typeof(string),
				"error",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "Update", paramObjRef));
			method.Statements.Add(updateDataDeclaration);

			CodeMethodReturnStatement returnFailState = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression serviceFalseExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Fail"),
				new CodeArgumentReferenceExpression("error")
				);
			returnFailState.Expression = serviceFalseExp;

			CodeConditionStatement errorNullStatement = new CodeConditionStatement(
			new CodeMethodInvokeExpression(new CodeSnippetExpression("string"), "IsNullOrEmpty", new CodeArgumentReferenceExpression("error")), // string başına @ekliyor
			new CodeStatement[] { returnFailState }
			//new CodeStatement[] { new CodeCommentStatement("Else block. If condition is false, execute these statements.") }
			);
			method.Statements.Add(errorNullStatement);

			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression serviceExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeSnippetExpression("null")
				);
			returnState.Expression = serviceExp;
			method.Statements.Add(returnState);
			return method;
		}

		public CodeMemberMethod GenerateDeleteAction(string tableName)
		{
			// DELETE ACTION	
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "Delete";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			//delete body
			CodeVariableDeclarationStatement dataDeclaration = new CodeVariableDeclarationStatement(
					typeof(string),
					"error",
					new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "Delete"
					, new CodeArgumentReferenceExpression("id")
					, new CodeMethodInvokeExpression(null, "GetUserId")
				)
			);
			method.Statements.Add(dataDeclaration);

			CodeMethodReturnStatement deleteErrorReturnStateFailed = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression mvcResponseNoDataFailed = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Fail"),
				new CodeArgumentReferenceExpression("error")
				);
			deleteErrorReturnStateFailed.Expression = mvcResponseNoDataFailed;

			CodeMethodReturnStatement returnError = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression serviceObjFalseCreateExp = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Fail"),
				new CodeArgumentReferenceExpression("error")
				);
			returnError.Expression = serviceObjFalseCreateExp;

			CodeConditionStatement errorNullStatement = new CodeConditionStatement(
			new CodeMethodInvokeExpression(new CodeSnippetExpression("string"), "IsNullOrEmpty", new CodeArgumentReferenceExpression("error")),
			new CodeStatement[] { returnError }
			);
			method.Statements.Add(errorNullStatement);

			CodeMethodReturnStatement returnSuccess = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression mvcSuccess = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeSnippetExpression("null")
				);
			returnSuccess.Expression = mvcSuccess;
			method.Statements.Add(returnSuccess);
			return method;
		}

		public CodeMemberMethod GenerateGetByIDAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetByID";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<{tableName}>");
			method.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));

			CodeVariableDeclarationStatement dataDeclarationGet = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "GetByID", new CodeArgumentReferenceExpression("id")
			));
			method.Statements.Add(dataDeclarationGet);

			CodeMethodReturnStatement returnData = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression responseSuccess = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<{tableName}>"), "Success"),
				new CodeArgumentReferenceExpression("data")
				);
			returnData.Expression = responseSuccess;
			method.Statements.Add(returnData);
			return method;
		}

		public CodeMemberMethod GenerateGetAllAction(string tableName)
		{
			CodeMemberMethod method = new CodeMemberMethod();
			method.Name = "GetAll";
			method.Attributes = MemberAttributes.Public;
			method.ReturnType = new CodeTypeReference($@"MVCResponse<IEnumerable<{tableName}>>");

			CodeVariableDeclarationStatement dataDeclarationGetAll = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{tableName}Service"), "GetAll")
			);
			method.Statements.Add(dataDeclarationGetAll);

			CodeMethodReturnStatement returnState = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression responseSuccess = new CodeMethodInvokeExpression(
				new CodeMethodReferenceExpression(new CodeArgumentReferenceExpression($@"MVCResponse<IEnumerable<{tableName}>>"), "Success"),
				new CodeArgumentReferenceExpression("data")
				);
			returnState.Expression = responseSuccess;
			method.Statements.Add(returnState);
			return method;
		}

		public void Build()
		{
			CodeDomProvider provider = CodeDomProvider.CreateProvider("CSharp");
			CodeGeneratorOptions options = new CodeGeneratorOptions();
			options.BracingStyle = "C";

			foreach (var tableUnit in tableUnits)
			{
				using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}{tableUnit.Key}Controller.cs"))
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
