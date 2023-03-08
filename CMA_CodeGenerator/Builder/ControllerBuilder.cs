using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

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
			// ADD ACTION	
			CodeMemberMethod addMethod = new CodeMemberMethod();
			addMethod.Name = "Add";
			addMethod.Attributes = methodAttributes;
			addMethod.CustomAttributes.Add(postAttr);
			addMethod.ReturnType = mvcResponseType;
			addMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"newObj"));
			CodeFieldReferenceExpression paramNewObjRef = new CodeFieldReferenceExpression(null, $@"newObj");
			// add body

			CodeVariableDeclarationStatement addErrorDeclaration = new CodeVariableDeclarationStatement(
				typeof(string),
				"error",
				new CodeMethodInvokeExpression(null, "string.Join"
				,new CodePrimitiveExpression(";")
				,new CodeMethodReferenceExpression(null, "ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)")
				));

			CodeMethodReturnStatement addErrorReturnState = new CodeMethodReturnStatement();
			CodeObjectCreateExpression serviceObjFalseCreateExp =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{table.Name}>"),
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
				new CodeMethodInvokeExpression(thisServiceReferance, "Add", paramNewObjRef));
			addMethod.Statements.Add(dataDeclaration);

			CodeMethodReturnStatement addReturnState = new CodeMethodReturnStatement();
			CodeObjectCreateExpression serviceObjCreateExp =
				new CodeObjectCreateExpression(
					new CodeTypeReference($@"MVCResponse<{table.Name}>"), // oluşturulacak objenin tipi
					new CodePrimitiveExpression(true),  // diğer parametler constructor'a parametre olarak ekleniyor 
					new CodePrimitiveExpression(null),
					new CodeFieldReferenceExpression(null,"data")
				);
			addReturnState.Expression = serviceObjCreateExp;
			addMethod.Statements.Add( addReturnState );
			classObj.Members.Add(addMethod);

			// UPDATE ACTION	
			CodeMemberMethod updateMethod = new CodeMemberMethod();
			updateMethod.Name = "Update";
			updateMethod.Attributes = methodAttributes;
			updateMethod.CustomAttributes.Add(postAttr);
			updateMethod.ReturnType = mvcResponseType;
			updateMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"obj"));
			CodeFieldReferenceExpression paramObjRef = new CodeFieldReferenceExpression(null, $@"obj");
			//update body
			updateMethod.Statements.Add(modelValidStatement);
			CodeVariableDeclarationStatement updateDataDeclaration = new CodeVariableDeclarationStatement(
				"var",
				"data",
				new CodeMethodInvokeExpression(thisServiceReferance, "Update", paramObjRef));
			updateMethod.Statements.Add(updateDataDeclaration);
			updateMethod.Statements.Add(addReturnState);
			classObj.Members.Add(updateMethod);

			// DELETE ACTION	
			CodeMemberMethod deleteMethod = new CodeMemberMethod();
			deleteMethod.Name = "Delete";
			deleteMethod.Attributes = methodAttributes;
			deleteMethod.CustomAttributes.Add(postAttr);
			deleteMethod.ReturnType = mvcResponseType;
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			classObj.Members.Add(deleteMethod);

			// GET ACTION	
			CodeMemberMethod getMethod = new CodeMemberMethod();
			getMethod.Name = "Get";
			getMethod.Attributes = methodAttributes;
			getMethod.CustomAttributes.Add(postAttr);
			getMethod.ReturnType = mvcResponseType;
			getMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			classObj.Members.Add(getMethod);

			// GETALL ACTION	
			CodeMemberMethod getAllMethod = new CodeMemberMethod();
			getAllMethod.Name = "GetAll";
			getAllMethod.Attributes = methodAttributes;
			getAllMethod.CustomAttributes.Add(postAttr);
			getAllMethod.ReturnType = mvcResponseType;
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
