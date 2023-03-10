using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator
{
	public class TypeConvertHelper
	{
		public static System.Type ConvertFromSqlType(string type)
		{
			if (type.Equals("nvarchar")
				|| type.Equals("varchar")
				|| type.Equals("char")
				|| type.Equals("nchar")
				|| type.Equals("ntext")
				|| type.Equals("text")
			   )
				return typeof(string);

			else if (type.Equals("int"))
				return typeof(int);

			else if (type.Equals("bigint"))
				return typeof(long);

			else if (type.Equals("smallint"))
				return typeof(short);

			else if (
				type.Equals("binary")
				|| type.Equals("varbinary")
				|| type.Equals("image")
				|| type.Equals("timestamp")
				)
				return typeof(byte[]);

			else if (
				type.Equals("bit")
				|| type.Equals("tinyint")
				)
				return typeof(byte);

			else if (
				type.Equals("date")
				|| type.Equals("datetime")
				|| type.Equals("datetime2")
				|| type.Equals("smalldatetime")
				)
				return typeof(DateTime);

			else if (type.Equals("datetimeoffset"))
				return typeof(DateTimeOffset);

			else if (type.Equals("time"))
				return typeof(TimeSpan);

			else if (
				type.Equals("decimal")
				|| type.Equals("money")
				|| type.Equals("smallmoney")
				|| type.Equals("numeric")
				)
				return typeof(decimal);

			else if (
				type.Equals("float")
				|| type.Equals("real")
				)
				return typeof(float);

			else if (type.Equals("sql_variant"))
				return typeof(object);

			else if (type.Equals("uniqueidentifier"))
				return typeof(Guid);


			// ********************************
			// önceki generatorda verilmemiş
			else if (type.Equals("geography"))
				return typeof(string);

			else if (type.Equals("geometry"))
				return typeof(string);

			else if (type.Equals("hierarchyid"))
				return typeof(string);

			else if (type.Equals("xml"))
				return typeof(string); // önceki generatorda "Xml" tipi basıyor

			return null;

		}

		public static bool IsAutoNumericField(string type)
		{
			return (type == "bigint"
				|| type == "bit"
				|| type == "decimal"
				|| type == "float"
				|| type == "int"
				|| type == "money"
				|| type == "numeric"
				|| type == "real"
				|| type == "smallint"
				|| type == "smallmoney"
				|| type == "tinyint"
				);
		}

		public static bool IsDateField(string type)
		{
			return (type == "date"
				|| type == "datetime"
				|| type == "datetime2"
				|| type == "datetimeoffset"
				|| type == "smalldatetime"
				|| type == "time"
				);
		}

		public static string ConvertFromSqlToString(string type)
		{
			if (type.Equals("nvarchar")
				|| type.Equals("varchar")
				|| type.Equals("char")
				|| type.Equals("nchar")
				|| type.Equals("ntext")
				|| type.Equals("text")
			   )
				return "string";

			else if (type.Equals("int"))
				return "int";

			else if (type.Equals("bigint"))
				return "long";

			else if (type.Equals("smallint"))
				return "short";

			else if (
				type.Equals("binary")
				|| type.Equals("varbinary")
				|| type.Equals("image")
				|| type.Equals("timestamp")
				)
				return "byte[]";

			else if (
				type.Equals("bit")
				|| type.Equals("tinyint")
				)
				return "byte";

			else if (
				type.Equals("date")
				|| type.Equals("datetime")
				|| type.Equals("datetime2")
				|| type.Equals("smalldatetime")
				)
				return "DateTime";

			else if (type.Equals("datetimeoffset"))
				return "DateTimeOffset";

			else if (type.Equals("time"))
				return "TimeSpan";

			else if (
				type.Equals("decimal")
				|| type.Equals("money")
				|| type.Equals("smallmoney")
				|| type.Equals("numeric")
				)
				return "decimal";

			else if (
				type.Equals("float")
				|| type.Equals("real")
				)
				return "float";

			else if (type.Equals("sql_variant"))
				return "object";

			else if (type.Equals("uniqueidentifier"))
				return "Guid";

			else if (type.Equals("geography"))
				return "string";

			else if (type.Equals("geometry"))
				return "string";

			else if (type.Equals("hierarchyid"))
				return "string";

			else if (type.Equals("xml"))
				return "string";

			return null;

		}

		public static string? FirstCharToLowerCase(string? str)
		{
			if (!string.IsNullOrEmpty(str) && char.IsUpper(str[0]))
				return str.Length == 1 ? char.ToLower(str[0]).ToString() : char.ToLower(str[0]) + str[1..];

			return str;
		}
	}
}
