using CMA_CodeGenerator.Builder.ViewBuilders.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CMA_CodeGenerator.Builder.ViewBuilders
{
	public class CSSBuilder:ICSSBuilder
	{
		string content;
		List<Element> elements;
		public CSSBuilder()
		{
			elements = new List<Element>();
			Fill();
		}

		public void Fill()
		{
			//ORNEK KULLANI

			//Element e = CreateElement("h1");
			//e.AddProperty("color", "navy");
			//e.AddProperty("font-size", 25);
			//AddElement(e);
		}
		public string Build()
		{
			return content;
		}

		public Element CreateElement(string selector)
		{
			Element e = new Element(selector);
			return e;
		}

		public void AddElement(Element e)
		{
			content += e;
		}
	}

	public class Element
	{
		public string selector;
		public Dictionary<string, string> properties;
		public Element(string selector)
		{
			this.selector = selector;
			properties = new Dictionary<string, string>();
		}

		public void AddProperty(string keyword,string value)
		{
			properties.Add(keyword, value);
		}

		public void AddProperty(string keyword, int value)
		{
			properties.Add(keyword, value.ToString());
		}
		override
		public string ToString()
		{
			string body = "";
			foreach (var prop in properties)
			{
				body += $"{Environment.NewLine}\t{prop.Key}: {prop.Value};";
			}
			return $"{Environment.NewLine}{selector} {{{body}{Environment.NewLine}}}";
		}

	}
}
