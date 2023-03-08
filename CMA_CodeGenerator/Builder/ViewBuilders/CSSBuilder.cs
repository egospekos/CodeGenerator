using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder.ViewBuilders
{
	public class CSSBuilder
	{
		string content;
		public CSSBuilder(DatabaseTable table)
		{
			content = "";
		}
		public string Build()
		{
			return content;
		}
	}
}
