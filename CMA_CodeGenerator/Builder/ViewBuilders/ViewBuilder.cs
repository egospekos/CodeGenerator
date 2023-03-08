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

        public ViewBuilder(string path)
        {
            tableUnits = new Dictionary<string, Content>();
            folderPath = path;
        }
        public void AddTable(DatabaseTable table)
        {
            Content content = new Content();
            content.cssBuilder = new CSSBuilder(table);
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
                using (StreamWriter sourceWriter = new StreamWriter($@"{folderPath}{tableUnit.Key}.cshtml"))
                {
                    sourceWriter.WriteLine($@"<style>{Environment.NewLine}{tableUnit.Value.cssBuilder.Build()}{Environment.NewLine}</style>");
                    sourceWriter.WriteLine($@"{Environment.NewLine}<html>{Environment.NewLine}{tableUnit.Value.htmlBuilder.Build()}{Environment.NewLine}</html>");
                    sourceWriter.WriteLine($@"{Environment.NewLine}<script>{Environment.NewLine}{tableUnit.Value.jsBuilder.Build()}{Environment.NewLine}</script>");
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
        public CSSBuilder cssBuilder { get; set; }
        public HTMLBuilder htmlBuilder { get; set; }
        public JSBuilder jsBuilder { get; set; }
    }
}
