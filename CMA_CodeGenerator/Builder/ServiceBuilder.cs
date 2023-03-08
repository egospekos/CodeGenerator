using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

			CodeNamespace namespaceObj = new CodeNamespace("CMA.Daooooo");

			CodeTypeDeclaration classObj = new CodeTypeDeclaration($@"I{table.Name}Service");
			classObj.IsInterface = true;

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
