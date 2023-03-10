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
			constructor.Parameters.Add(new CodeParameterDeclarationExpression(typeof(string), $@"connectionStringName = null"));
            constructor.BaseConstructorArgs.Add(new CodeArgumentReferenceExpression("configuration"));
            constructor.BaseConstructorArgs.Add(new CodeArgumentReferenceExpression("connectionStringName"));
			classObj.Members.Add(constructor);

			CodeMemberMethod addMethod = new CodeMemberMethod();
            addMethod.Name = "Add";
			addMethod.Attributes = MemberAttributes.Public;
			addMethod.ReturnType = new CodeTypeReference(typeof(string));
			addMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));

            CodeMethodReturnStatement noErrorStatement = new CodeMethodReturnStatement();
			noErrorStatement.Expression = new CodePrimitiveExpression("");

            CodeMethodInvokeExpression baseInsert = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(),"Insert", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));

			CodeConditionStatement addCondition = new CodeConditionStatement(
			baseInsert,
			new CodeStatement[] { noErrorStatement }
			);
			addMethod.Statements.Add(addCondition);

			CodeMethodReturnStatement errorStatement = new CodeMethodReturnStatement();
			errorStatement.Expression = new CodePrimitiveExpression("DBAdd");
            addMethod.Statements.Add(errorStatement);

			classObj.Members.Add(addMethod);

            //
			CodeMemberMethod updateMethod = new CodeMemberMethod();
			updateMethod.Name = "Update";
			updateMethod.Attributes = MemberAttributes.Public;
			updateMethod.ReturnType = new CodeTypeReference(typeof(string));
			updateMethod.Parameters.Add(new CodeParameterDeclarationExpression($@"{table.Name}", $@"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));
			CodeMethodInvokeExpression baseUpdate = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "Update", new CodeArgumentReferenceExpression($"{TypeConvertHelper.FirstCharToLowerCase(table.Name)}"));

			CodeConditionStatement updateCondition = new CodeConditionStatement(
			baseUpdate,
			new CodeStatement[] { noErrorStatement }
			);
			updateMethod.Statements.Add(updateCondition);
			CodeMethodReturnStatement errorUpdateStatement = new CodeMethodReturnStatement();
			errorUpdateStatement.Expression = new CodePrimitiveExpression("DBUpdate");
			updateMethod.Statements.Add(errorUpdateStatement);
			classObj.Members.Add(updateMethod);

            //
			CodeMemberMethod deleteMethod = new CodeMemberMethod();
			deleteMethod.Name = "Delete";
			deleteMethod.Attributes = MemberAttributes.Public;
			deleteMethod.ReturnType = new CodeTypeReference(typeof(string));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			deleteMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"userId"));
			CodeMethodInvokeExpression baseDelete = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "Delete", new CodeArgumentReferenceExpression("id"));

			CodeConditionStatement deleteCondition = new CodeConditionStatement(
			baseDelete,
			new CodeStatement[] { noErrorStatement }
			);
			deleteMethod.Statements.Add(deleteCondition);
			CodeMethodReturnStatement errorDeleteStatement = new CodeMethodReturnStatement();
			errorDeleteStatement.Expression = new CodePrimitiveExpression("DBDelete");
			deleteMethod.Statements.Add(errorDeleteStatement);
			classObj.Members.Add(deleteMethod);

			//GET
			CodeMemberMethod getMethod = new CodeMemberMethod();
			getMethod.Name = "Get";
			getMethod.Attributes = MemberAttributes.Public;
			getMethod.ReturnType = new CodeTypeReference($@"{table.Name}");
			getMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));

			CodeMethodReturnStatement returnGetStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseGet = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "GetByID", new CodeArgumentReferenceExpression("id"));
			returnGetStatement.Expression= baseGet;
			getMethod.Statements.Add(returnGetStatement);
			classObj.Members.Add(getMethod);

			CodeMemberMethod getAllMethod = new CodeMemberMethod();
			getAllMethod.Name = "GetAll";
			getAllMethod.Attributes = MemberAttributes.Public;
			getAllMethod.ReturnType = new CodeTypeReference($@"IEnumerable<{table.Name}>");
			getAllMethod.Parameters.Add(new CodeParameterDeclarationExpression(typeof(int), $@"id"));
			CodeMethodReturnStatement returnGetAllStatement = new CodeMethodReturnStatement();
			CodeMethodInvokeExpression baseGetAll = new CodeMethodInvokeExpression(new CodeBaseReferenceExpression(), "GetAll");
			returnGetAllStatement.Expression = baseGetAll;
			getAllMethod.Statements.Add(returnGetAllStatement);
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
