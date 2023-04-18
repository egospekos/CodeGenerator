using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder
{
	public interface IStructuralBuilder
	{
		public void AddTable(DatabaseTable table);
		public void Build();
	}
}
