using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder.ViewBuilders
{
	public class JSBuilder
	{
		string content;
		DatabaseTable table;
		public JSBuilder(DatabaseTable table)
		{
			this.table = table;
			content = "";
			content +=
				$@"
	{GenDOMLoadedFunction()}

	{GenInitNumberDatesFunc()}
	
	{GenBindClickFunc()}

	{GenInitializeTableFunc()}

	{GenRefreshTableFunc()}

	{GenAddFunc()}

	{GenUpdateFunc()}

	{GenDateMomentFunc()}

	{GenInitAddUpdateSelectsFunc()}

	{GenDeleteFunc()}

	";
		}

		public string GenDOMLoadedFunction()
		{
			string response = $@"$(function () {{
		InitializeTable{table.Name}();
		InitNumberDates_{table.Name}();
		BindClick_{table.Name}();
	}});";
			return response;
		}
		public string GenInitNumberDatesFunc()
		{
			string response = $@"$function InitNumberDates_{table.Name}() {{

		//format numbers
		autoNumeric($(""#add{table.Name}ModalDiv"").find(""#Page""), null, null, '0', '@System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator', '@System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator');

	}}";
			return response;
		}

		public string GenBindClickFunc()
		{
			string response = $@"function BindClick_{table.Name}() {{

		$(""#addBooksModalDiv"").find("".btn-success"").on(""click"", function () {{

			var newObj = {{}};

			newObj.Name = $(""#addBooksModalDiv"").find(""#Name"").val();
			//nullable
			if (newObj.Name.length == 0)
				delete newObj.Name;

			newObj.Page = GetNumericVal($(""#addBooksModalDiv"").find(""#Page""));
			//nullable
			if (newObj.Page.length == 0)
				delete newObj.Page;



			var data;
			var url;
			if ($(""#addBooksModalDiv"").attr(""openType"") == ""1"") //update
			{{
				url = '@Url.Action(""Update"", ""Book"")';
				data = {{ obj: newObj }};
			}}
			else //add
			{{
				url = '@Url.Action(""Add"", ""Book"")';
				data = {{ newObj: newObj }};
			}}

			$(""#addBooksModalDiv"").find("".loader"").show();
			$(""#addBooksModalDiv"").find("".modal-footer"").find(""button"").hide();

			Send(url, ""POST"", data, function (msg) {{
				$(""#addBooksModalDiv"").find("".loader"").hide();
				$(""#addBooksModalDiv"").find("".modal-footer"").find(""button"").show();

				$(""#addBooksModalDiv"").modal('hide');
				//showSuccess('SuccessMessage');
				console.log('SuccessMessage');
				refreshTable_Books();
			}}, function () {{
				$(""#addBooksModalDiv"").find("".loader"").hide();
				$(""#addBooksModalDiv"").find("".modal-footer"").find(""button"").show();
			}});
		}});
	}}";
			return response;
		}

		public string GenInitializeTableFunc()
		{
			string response = $@"function InitializeTableBooks() {{
		//$.ajax({{
		//	url: ""/Book/GetAll"",
		//	data: {{}},
		//	success: function (result) {{
		//		console.log(result);
		//	}}
		//}});
		
		//Send('@Url.Action(""GetAll"", ""Book"")', ""GET"", data, function (msg) {{
		//	console.log(msg);
		//}}, function () {{
		//}});

		var table = $(""#BooksTable"").DataTable({{
			""language"": {{
				""url"": '@Url.Content(""~/components/datatable/language/""+System.Threading.Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName+"".json"")'
			}},
			dom:
				""<'row'<'col-sm-3'l><'col-sm-3 text-right'B><'col-sm-6'f>><'row'<'col-sm-12'tr>>< 'row'<'col-sm-5'i><'col-sm-7'p>>"",
			select: {{
				info: false, style: 'single'
			}},
			buttons: [
				{{
					extend: 'collection',
					text: 'Export',
					buttons: ['copy', 'excel', 'csv', 'pdf', 'print']
				}}
			],
			""lengthMenu"": [[10, 25, 50, 100, 500, 1000, -1], [10, 25, 50, 100, 500, 1000, 'All']],
			""paging"": true,
			""ordering"": true,
			""info"": true,
			""responsive"": true,
			""processing"": false,
			""deferRender"": true,
			""serverSide"": false,
			""sorting"": [],
			""ajax"": function (data, callback, settings) {{
				//$.ajax({{
				//	url: ""/Book/GetAll"",
				//	data: {{}},
				//	success: function (result) {{
				//		console.log(result);
				//		callback(result);
				//	}}
				//}});
				Send('@Url.Action(""GetAll"", ""Book"")', ""GET"", data, function (msg) {{
					callback(msg);
				}}, function () {{
					callback({{ data: [] }});
				}});
			}},
			""createdRow"": function (row, data, index) {{
				$(row).on(""click"", function () {{
				}});

				$(row).on(""dblclick"", function () {{
					update_Books();
				}});
			}},
			""fnFooterCallback"": function (row, data, index) {{
			}},
			""fnInitComplete"": function (oSettings, json) {{
			}},
			""columns"": [
				{{ ""data"": ""name"", ""sType"": ""string"", orderable: true }},
				{{ ""data"": ""page"", ""sType"": ""num"", orderable: true }}
			],
			""iDisplayLength"": 10
		}});

	}}";
			return response;
		}

		public string GenRefreshTableFunc()
		{
			string response = $@"function refreshTable_Books() {{
		var table = $(""#BooksTable"").DataTable();
		table.ajax.reload();
	}}";
			return response;
		}

		public string GenAddFunc()
		{
			string response = $@"function add_Books() {{
		InitAddUpdateSelects(function () {{
			//clear inputs or set defaults
			$(""#addBooksModalDiv"").find(""#Name"").val('');
			SetNumericVal($(""#addBooksModalDiv"").find(""#Page""), '');

			$(""#addBooksModalDiv"").find("".loader"").hide();
			$(""#addBooksModalDiv"").find("".modal-footer"").find(""button"").show();

			$(""#addBooksModalDiv"").attr(""openType"", ""0""); //add
			$(""#addBooksModalDiv"").find("".modal-title"").text('AddTitle');
			$(""#addBooksModalDiv"").modal('show');
		}});
	}}";
			return response;
		}

		public string GenUpdateFunc()
		{
			string response = $@"function update_Books() {{
		var table = $(""#BooksTable"").DataTable();
		if (table.rows('.selected').data().length == 0) {{
			//showError('SelectRow');
			console.log('select row');
			return;
		}}
		var row = table.rows('.selected').data()[0];

		InitAddUpdateSelects(function () {{
			//set inputs
			console.log(""***"");
			console.log(row);
			console.log(""***""); 
			$(""#addBooksModalDiv"").find(""#Name"").val(row.name);
			SetNumericVal($(""#addBooksModalDiv"").find(""#Page""), row.page); // row.Page

			$(""#addBooksModalDiv"").find("".loader"").hide();
			$(""#addBooksModalDiv"").find("".modal-footer"").find(""button"").show();

			$(""#addBooksModalDiv"").attr(""openType"", ""1""); //update
			$(""#addBooksModalDiv"").find("".modal-title"").text('UpdateTitle');
			$(""#addBooksModalDiv"").modal('show');
		}});
	}}";
			return response;
		}

		public string GenDateMomentFunc()
		{
			string response = $@"function DateMoment(date) {{
		if (date == null || date.length == 0)
			return null;
		return moment(date);
	}}";
			return response;
		}

		public string GenInitAddUpdateSelectsFunc()
		{
			string response = $@"function InitAddUpdateSelects(callbackFunc) {{
		//format selects
		callbackFunc();
	}}";
			return response;
		}

		public string GenDeleteFunc()
		{
			string response = $@"function delete_Books() {{
		var table = $(""#BooksTable"").DataTable();
		if (table.rows('.selected').data().length == 0) {{
			//showError('select row');
			console.log('select row');
			return;
		}}
		var id = table.rows('.selected').data()[0].Id;

		ConfirmDial('DeleteRowConfirm', function () {{
			Send('@Url.Action(""Delete"", ""Book"")', ""POST"", {{ id: id }}, function (msg) {{
				//showSuccess('SuccessMessage');
				console.log('SuccessMessage');
				table.ajax.reload();
			}}, null);
		}}, null);
	}}";
			return response;
		}

		public string aa()
		{
			string response = $@"";
			return response;
		}

		public string aaa()
		{
			string response = $@"";
			return response;
		}

		public string aaaaa()
		{
			string response = $@"";
			return response;
		}

		public string aaaaaaaa()
		{
			string response = $@"";
			return response;
		}

		public string Build()
		{
			return content;
		}
	}
}
