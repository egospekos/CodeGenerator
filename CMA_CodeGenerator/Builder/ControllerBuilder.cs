using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace CMA_CodeGenerator.Builder
{
	public class ControllerBuilder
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
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Business"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Core.Entity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Entity.Authorization"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("CMA.Web.Models"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("Microsoft.AspNetCore.Identity"));
			namespaceObj.Imports.Add(new CodeNamespaceImport("Microsoft.AspNetCore.Mvc"));

			CodeTypeDeclaration classObj = new CodeTypeDeclaration($@"{table.Name}Controller");
			classObj.IsClass = true;
			classObj.BaseTypes.Add("Controller");

			//service field
			CodeMemberField serviceInjectionField = new CodeMemberField();
			serviceInjectionField.Attributes = MemberAttributes.Public;
			serviceInjectionField.Name = @$"_{table.Name}Service";
			serviceInjectionField.Type = new CodeTypeReference(@$"I{table.Name}Service");
			classObj.Members.Add(serviceInjectionField);

			// CTOR
			CodeConstructor constructor = new CodeConstructor();
			constructor.Attributes = MemberAttributes.Public;
			constructor.Parameters.Add(new CodeParameterDeclarationExpression($@"I{table.Name}Service", $@"{table.Name}Service"));


			CodeFieldReferenceExpression thisServiceReferance = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), $@"_{table.Name}Service");
			constructor.Statements.Add(new CodeAssignStatement(
					thisServiceReferance
					, new CodeArgumentReferenceExpression($@"{table.Name}Service"))
				);
			classObj.Members.Add(constructor);


			// index
			CodeMemberMethod indexMethod = new CodeMemberMethod();
			indexMethod.Attributes = MemberAttributes.Public;
			indexMethod.Name = "Index";
			indexMethod.ReturnType = new CodeTypeReference("IActionResult");
			CodeMethodReturnStatement returnStatement = new CodeMethodReturnStatement();
			returnStatement.Expression = new CodeMethodInvokeExpression(null,"View");
			indexMethod.Statements.Add(returnStatement);
			classObj.Members.Add(indexMethod);

			// CRUD ortak alanlar
			CodeTypeReference mvcResponseType = new CodeTypeReference($@"MVCResponse<{table.Name}>");
			CodeAttributeDeclaration postAttr = new CodeAttributeDeclaration(new CodeTypeReference("HttpPost"));
			MemberAttributes methodAttributes =  MemberAttributes.Public;
			CodeFieldReferenceExpression serviceReferanceExpression = new CodeFieldReferenceExpression(null, $@"_{table.Name}Service");
			// ADD ACTION
			classObj.Members.Add(GenerateAddAction(table.Name));
			classObj.Members.Add(GenerateUpdateAction(table.Name));
			classObj.Members.Add(GenerateDeleteAction(table.Name));
			classObj.Members.Add(GenerateGetAction(table.Name));
			classObj.Members.Add(GenerateGetAllAction(table.Name));



			namespaceObj.Types.Add(classObj);
			compileUnit.Namespaces.Add(namespaceObj);
			tableUnits.Add(table.Name, compileUnit);
		}

		public CodeMemberMethod GenerateAddAction(string name)
		{
			CodeTypeReference mvcResponseType = new CodeTypeReference($@"MVCResponse<{name}>");
			CodeAttributeDeclaration postAttr = new CodeAttributeDeclaration(new CodeTypeReference("HttpPost"));
			MemberAttributes methodAttributes = MemberAttributes.Public;
			CodeFieldReferenceExpression serviceReferanceExpression = new CodeFieldReferenceExpression(null, $@"_{name}Service");






			CodeMemberMethod addMethod = new CodeMemberMethod();

			addMethod.Name = "Add";
			addMethod.Attributes = MemberAttributes.Public;
			addMethod.CustomAttributes.Add(new CodeAttributeDeclaration(new CodeTypeReference("HttpPost")));
			addMethod.ReturnType = new CodeTypeReference($@"MVCResponse<{name}>");
			addMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{name}", $@"newObj"));
			CodeFieldReferenceExpression paramNewObjRef = new CodeFieldReferenceExpression(null, $@"newObj");
			// add body

			CodeVariableDeclarationStatement addErrorDeclaration = new CodeVariableDeclarationStatement(
				typeof(string),
				"error",
				new CodeMethodInvokeExpression(null, "string.Join"
				, new CodePrimitiveExpression(";")
				, new CodeMethodReferenceExpression(null, "ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)")
				));

			CodeMethodReturnStatement addErrorReturnState = new CodeMethodReturnStatement();
			CodeObjectCreateExpression serviceObjFalseCreateExp =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"),
					new CodePrimitiveExpression(false),
					new CodePrimitiveExpression(null),
					new CodeFieldReferenceExpression(null, "error")
				);
			addErrorReturnState.Expression = serviceObjFalseCreateExp;

			CodeConditionStatement modelValidStatement = new CodeConditionStatement(
			new CodeVariableReferenceExpression("!ModelState.IsValid"),
			new CodeStatement[] { addErrorDeclaration, addErrorReturnState }
			//new CodeStatement[] { new CodeCommentStatement("Else block. If condition is false, execute these statements.") }
			);
			addMethod.Statements.Add(modelValidStatement);

			CodeVariableDeclarationStatement dataDeclaration = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(serviceReferanceExpression, "Add", paramNewObjRef));
			addMethod.Statements.Add(dataDeclaration);

			CodeMethodReturnStatement addReturnState = new CodeMethodReturnStatement();
			CodeObjectCreateExpression serviceObjCreateExp =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"), // oluşturulacak objenin tipi
					new CodePrimitiveExpression(true),  // diğer parametler constructor'a parametre olarak ekleniyor 
					new CodePrimitiveExpression(null),
					new CodeFieldReferenceExpression(null, "data")
				);
			addReturnState.Expression = serviceObjCreateExp;
			addMethod.Statements.Add(addReturnState);
			return addMethod;
		}

		public CodeMemberMethod GenerateUpdateAction(string name)
		{
			CodeMemberMethod updateMethod = new CodeMemberMethod();
			//// UPDATE ACTION
			updateMethod.Name = "Update";
			updateMethod.Attributes = MemberAttributes.Public;
			updateMethod.CustomAttributes.Add(new CodeAttributeDeclaration(new CodeTypeReference("HttpPost")));
			updateMethod.ReturnType = new CodeTypeReference($@"MVCResponse<{name}>");
			updateMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{name}", $@"obj"));
			CodeFieldReferenceExpression paramObjRef = new CodeFieldReferenceExpression(null, $@"obj");
			//update body
			CodeVariableDeclarationStatement addErrorDeclaration = new CodeVariableDeclarationStatement(
				typeof(string),
				"error",
				new CodeMethodInvokeExpression(null, "string.Join"
				, new CodePrimitiveExpression(";")
				, new CodeMethodReferenceExpression(null, "ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)")
				));

			CodeMethodReturnStatement addErrorReturnState = new CodeMethodReturnStatement();
			CodeObjectCreateExpression serviceObjFalseCreateExp =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"),
					new CodePrimitiveExpression(false),
					new CodePrimitiveExpression(null),
					new CodeFieldReferenceExpression(null, "error")
				);
			addErrorReturnState.Expression = serviceObjFalseCreateExp;
			CodeConditionStatement modelValidStatement = new CodeConditionStatement(
			new CodeVariableReferenceExpression("!ModelState.IsValid"),
			new CodeStatement[] { addErrorDeclaration, addErrorReturnState }
			//new CodeStatement[] { new CodeCommentStatement("Else block. If condition is false, execute these statements.") }
			);
			updateMethod.Statements.Add(modelValidStatement);
			CodeVariableDeclarationStatement updateDataDeclaration = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{name}Service"), "Update", paramObjRef));
			updateMethod.Statements.Add(updateDataDeclaration);

			CodeMethodReturnStatement addReturnState = new CodeMethodReturnStatement();
			CodeObjectCreateExpression serviceObjCreateExp =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"), // oluşturulacak objenin tipi
					new CodePrimitiveExpression(true),  // diğer parametler constructor'a parametre olarak ekleniyor 
					new CodePrimitiveExpression(null),
					new CodeFieldReferenceExpression(null, "data")
				);
			addReturnState.Expression = serviceObjCreateExp;
			updateMethod.Statements.Add(addReturnState);
			return updateMethod;
		}

		public CodeMemberMethod GenerateDeleteAction(string name)
		{
			// DELETE ACTION	
			CodeMemberMethod deleteMethod = new CodeMemberMethod();
			deleteMethod.Name = "Delete";
			deleteMethod.Attributes = MemberAttributes.Public;
			deleteMethod.ReturnType = new CodeTypeReference($@"MVCResponse<{name}>");
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			//delete body
			CodeVariableDeclarationStatement deleteDataDeclaration = new CodeVariableDeclarationStatement(
					typeof(string),
					"error",
					new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{name}Service"), "Delete"
					, new CodeArgumentReferenceExpression("id")
					, new CodeMethodInvokeExpression(null, "GetUserId")
				)
			);
			deleteMethod.Statements.Add(deleteDataDeclaration);

			CodeMethodReturnStatement deleteErrorReturnStateFailed = new CodeMethodReturnStatement();
			CodeObjectCreateExpression mvcResponseNoDataFailed =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"),
					new CodePrimitiveExpression(false),
					new CodePrimitiveExpression(null),
					new CodeArgumentReferenceExpression("error")
				);
			deleteErrorReturnStateFailed.Expression = mvcResponseNoDataFailed;

			CodeMethodReturnStatement addErrorReturnState = new CodeMethodReturnStatement();
			CodeObjectCreateExpression serviceObjFalseCreateExp =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"),
					new CodePrimitiveExpression(false),
					new CodePrimitiveExpression(null),
					new CodeFieldReferenceExpression(null, "error")
				);
			addErrorReturnState.Expression = serviceObjFalseCreateExp;

			CodeConditionStatement errorNullStatement = new CodeConditionStatement(
			new CodeMethodInvokeExpression(new CodeArgumentReferenceExpression("string"), "IsNullOrEmpty", new CodeArgumentReferenceExpression("error")), // string başına @ekliyor
			new CodeStatement[] { addErrorReturnState }
			//new CodeStatement[] { new CodeCommentStatement("Else block. If condition is false, execute these statements.") }
			);
			deleteMethod.Statements.Add(errorNullStatement);

			CodeMethodReturnStatement deleteErrorReturnStateSuccess = new CodeMethodReturnStatement();
			CodeObjectCreateExpression mvcResponseNoDataSuccess =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"),
					new CodePrimitiveExpression(true),
					new CodePrimitiveExpression(null),
					new CodeArgumentReferenceExpression("error")
				);
			deleteErrorReturnStateSuccess.Expression = mvcResponseNoDataSuccess;
			deleteMethod.Statements.Add(deleteErrorReturnStateSuccess);
			return deleteMethod;
		}

		public CodeMemberMethod GenerateGetAction(string name)
		{
			// GET ACTION	
			CodeMemberMethod getMethod = new CodeMemberMethod();
			getMethod.Name = "Get";
			getMethod.Attributes = MemberAttributes.Public;
			getMethod.ReturnType = new CodeTypeReference($@"MVCResponse<{name}>");
			getMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));

			//get body

			CodeVariableDeclarationStatement dataDeclarationGet = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{name}Service"), "Get", new CodeArgumentReferenceExpression("id")
			));
			getMethod.Statements.Add(dataDeclarationGet);

			CodeMethodReturnStatement getDataReturnStatement = new CodeMethodReturnStatement();
			CodeObjectCreateExpression mvcResponseWithDataSuccess =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{name}>"),
					new CodePrimitiveExpression(true),
					new CodeArgumentReferenceExpression("data"),
					new CodePrimitiveExpression(null)
				);
			getDataReturnStatement.Expression = mvcResponseWithDataSuccess;
			getMethod.Statements.Add(getDataReturnStatement);
			return getMethod;
		}

		public CodeMemberMethod GenerateGetAllAction(string name)
		{
			// GETALL ACTION	
			CodeMemberMethod getAllMethod = new CodeMemberMethod();
			getAllMethod.Name = "GetAll";
			getAllMethod.Attributes = MemberAttributes.Public;
			getAllMethod.ReturnType = new CodeTypeReference($@"MVCResponse<IEnumerable<{name}>>");

			// get all body
			CodeVariableDeclarationStatement dataDeclarationGetAll = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(null, $@"_{name}Service"), "GetAll")
			);
			getAllMethod.Statements.Add(dataDeclarationGetAll);

			CodeMethodReturnStatement getAllDataReturnStatement = new CodeMethodReturnStatement();
			CodeObjectCreateExpression mvcResponseSuccessGetAll =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<IEnumerable<{name}>>"),
					new CodePrimitiveExpression(true),
					new CodeArgumentReferenceExpression("data"),
					new CodePrimitiveExpression(null)
				);
			getAllDataReturnStatement.Expression = mvcResponseSuccessGetAll;
			getAllMethod.Statements.Add(getAllDataReturnStatement);
			return getAllMethod;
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
