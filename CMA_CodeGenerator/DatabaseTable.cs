using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator
{
    public class DatabaseTable
    {
        public string Name { get; set; }
        public List<DatabaseColumn> Columns { get; }
        public DatabaseTable(string name)
        {
            this.Name = name;
            Columns = new List<DatabaseColumn>();
        }
        public void AddColumn(string colName,string colType)
        {
            Columns.Add(new DatabaseColumn(colName,colType));
        }
    }

    public class DatabaseColumn
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int maxlength { get; set; }
        public DatabaseColumn(string colName, string colType)
        {
            this.Name = colName;
            this.Type = colType;
        }
    }
}
