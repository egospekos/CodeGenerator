using CMA_CodeGenerator.Builder.ViewBuilders.Abstract;
using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder.ViewBuilders
{
    public class ViewBuilder
    {
        Dictionary<string, Content> tableUnits;
        string folderPath;
        string layoutPagePath;

        public ViewBuilder(string path,string layoutPagePath)
        {
            tableUnits = new Dictionary<string, Content>();
            folderPath = path;
			this.layoutPagePath = layoutPagePath;
        }
        public void AddTable(DatabaseTable table)
        {
            Content content = new Content();
            content.cssBuilder = new CSSBuilder();
            content.htmlBuilder = new HTMLBuilder(table);
            content.jsBuilder = new JSBuilder(table);
            tableUnits.Add(table.Name, content);
        }

        public void Build()
        {
            //CodeDomProvider provider = CodeDomProvider.CreateProvider("CSharp");
            //CodeGeneratorOptions options = new CodeGeneratorOptions();
            //options.BracingStyle = "C";

            foreach (var tableUnit in tableUnits)
            {
                string content = $@"@using Azure.Core

@{{

	Layout = ""{layoutPagePath}"";
}}";
                content += $@"{Environment.NewLine}";
                content += $@"<style>{Environment.NewLine}{tableUnit.Value.cssBuilder.Build()}{Environment.NewLine}</style>";
                content += $@"{Environment.NewLine}";
                content += $@"{Environment.NewLine}<html>{Environment.NewLine}{tableUnit.Value.htmlBuilder.Build()}{Environment.NewLine}</html>";
                content += $@"{Environment.NewLine}";
                content += $@"{Environment.NewLine}<script>{Environment.NewLine}{tableUnit.Value.jsBuilder.Build()}{Environment.NewLine}</script>";

				using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}{tableUnit.Key}.cshtml"))
                {
					sourceWriter.WriteLine(content);
                }
                //AddToSolution();
            }
        }

        private void AddToSolution()
        {
            throw new NotImplementedException();
        }
    }

    public class Content
    {
        public ICSSBuilder cssBuilder { get; set; }
        public IHTMLBuilder htmlBuilder { get; set; }
        public IJSBuilder jsBuilder { get; set; }
    }
}
