using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator
{
	public class Configuration
	{
		public string entityFolder { get; set; }
		public string repositoryFolder { get; set; }
		public string IrepositoryFolder { get; set; }
		public string serviceFolder { get; set; }
		public string IserviceFolder { get; set; }
		public string viewFolder { get; set; }
		public string controllerFolder { get; set; }
		public string layoutPagePath { get; set; }
	}
}
