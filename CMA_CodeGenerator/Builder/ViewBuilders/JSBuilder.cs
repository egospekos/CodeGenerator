using CMA_CodeGenerator.Builder.ViewBuilders.Abstract;
using Microsoft.Build.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder.ViewBuilders
{
	// DON'T FORMAT THE PAGE
	public class JSBuilder:IJSBuilder
	{
		string content;
		DatabaseTable table;
		public JSBuilder(DatabaseTable table)
		{
			this.table = table;
			content = "";
			content +=
				$@"
	{GenVariableDeclarations()}

	{GenDOMLoadedFunction()}

	{GenInitNumberDatesFunc()}
	
	{GenAddEntityFunc()}

	{GenUpdateEntityFunc()}

	{GenInitializeTableFunc()}

	{GenRefreshTableFunc()}

	{GenAddFunc()}

	{GenUpdateFunc()}

	{GenDateMomentFunc()}

	{GenInitAddUpdateSelectsFunc()}

	{GenDeleteFunc()}

	{GenCreateObjFunc()}

	{GenFieldFunc()}

	{GenModalStartFunc()}

	{GenModalEndFunc()}

	";
		}

		public string GenVariableDeclarations()
		{
			string response = $@"let detailModal;";
			return response;
		}
		public string GenDOMLoadedFunction()
		{
			string response = $@"$(function () {{
		detailModal = $(""#detailModalDiv"");
		InitializeTable{table.Name}();
		InitNumberDates_{table.Name}();
		BindClick_{table.Name}();
	}});";
			return response;
		}
		public string GenInitNumberDatesFunc()
		{
			string response = $@"function InitNumberDates_{table.Name}() {{
			
		//format numbers{GetFormatNumerics()}
		//format dates{GetFormatDates()}
		

	}}";
			return response;
		}

		public string GetFormatNumerics()
		{
			string response = "";
			foreach (var col in table.Columns)
				if (TypeConvertHelper.IsAutoNumericField(col.Type))
					response += $@"{getNumberDatesIndentation()}autoNumeric(GetField(""{col.Name}""), null, null, '0', '@System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator', '@System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator');";

			return response;
		}

		public string getNumberDatesIndentation()
		{
			return $"{Environment.NewLine}\t\t";
		}

		public string GetFormatDates()
		{
			string response = "";
			foreach (var col in table.Columns)
				if (TypeConvertHelper.IsDateField(col.Type))
					response += $@"{getNumberDatesIndentation()}DateTimeIt(GetField(""{col.Name}""), null, null, null, true, '@System.Threading.Thread.CurrentThread.CurrentCulture.Name');";

			return response;
		}

		public string GenCreateObjFunc()
		{
			string response = $@"function CreateObj(){{
		let newObj = {{}};

		{GetObjBindFields()}

		return newObj;
	}}";
			return response;
		}

		public string GenBindClickFunc()
		{
			string response = $@"function BindClick_{table.Name}() {{

		$(""#add{table.Name}ModalDiv"").find("".btn-success"").on(""click"", function () {{

			var newObj = CreateObj();

			var data;
			var url;
			if ($(""#add{table.Name}ModalDiv"").attr(""openType"") == ""1"") //update
			{{
				url = '@Url.Action(""Update"", ""{table.Name}"")';
				data = {{ obj: newObj }};
			}}
			else //add
			{{
				url = '@Url.Action(""Add"", ""{table.Name}"")';
				data = {{ newObj: newObj }};
			}}

			$(""#add{table.Name}ModalDiv"").find("".loader"").show();
			$(""#add{table.Name}ModalDiv"").find("".modal-footer"").find(""button"").hide();

			Send(url, ""POST"", data, function (msg) {{
				$(""#add{table.Name}ModalDiv"").find("".loader"").hide();
				$(""#add{table.Name}ModalDiv"").find("".modal-footer"").find(""button"").show();

				$(""#add{table.Name}ModalDiv"").modal('hide');
				//showSuccess('SuccessMessage');
				console.log('SuccessMessage');
				refresh_Datatable();
			}}, function () {{
				$(""#add{table.Name}ModalDiv"").find("".loader"").hide();
				$(""#add{table.Name}ModalDiv"").find("".modal-footer"").find(""button"").show();
			}});
		}});
	}}";
			return response;
		}

		public string GetObjBindFields()
		{
			string response = "";
			foreach (var col in table.Columns)
			{
				if (TypeConvertHelper.IsAutoNumericField(col.Type))
				{
					response += $@"{GetBindFieldIndentation()}newObj.{col.Name} = GetNumericVal(GetField(""{col.Name}""));
			//nullable
			if (newObj.{col.Name}.length == 0)
				delete newObj.{col.Name};{Environment.NewLine}";
				}
				else if (TypeConvertHelper.IsDateField(col.Type))
				{
					response += $@"{GetBindFieldIndentation()}newObj.{col.Name} = GetField(""{col.Name}"").find(""input:text"").val();
			//nullable
			if (newObj.{col.Name}.length == 0)
				delete newObj.{col.Name};{Environment.NewLine}";
				}
				else
				{
					response += $@"{GetBindFieldIndentation()}newObj.{col.Name} = GetField(""{col.Name}"").val();
			//nullable
			if (newObj.{col.Name}.length == 0)
				delete newObj.{col.Name};{Environment.NewLine}";
				}
			}
			return response;
		}

		public string GetBindFieldIndentation()
		{
			return $"{Environment.NewLine}\t\t\t";
		}

		public string GenInitializeTableFunc()
		{
			string response = $@"function InitializeTable{table.Name}() {{

		var table = $(""#{table.Name}Table"").DataTable({{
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
				{GetDatatableAjax()}
			}},
			""createdRow"": function (row, data, index) {{
				$(row).on(""click"", function () {{
				}});

				$(row).on(""dblclick"", function () {{
					update_{table.Name}();
				}});
			}},
			""fnFooterCallback"": function (row, data, index) {{
			}},
			""fnInitComplete"": function (oSettings, json) {{
			}},
			""columns"": [{GetDatatableColumns()}
			],
			""iDisplayLength"": 10
		}});

	}}";
			return response;
		}

		public string GetDatatableAjax()
		{
			string response = $@"Send('@Url.Action(""GetAll"", ""{table.Name}"")', ""GET"", data, function (msg) {{
					callback(msg);
				}}, function () {{
					callback({{ data: [] }});
				}});";
			return response;
		}

		public string GetDatatableColumns()
		{
			string response = $@"";
			foreach (var col in table.Columns)
			{
				if (TypeConvertHelper.IsDateField(col.Type))
				{
					response += $@"{GetDatatableColIndentation()}{{ ""data"": ""{col.Name}"", ""sType"": ""date"", orderable:true,
					""render"": function (data, type, full, meta) {{
						if (data != null && (type == 'display' || type == 'filter'))
							return moment(data).format(GetMomentDateTimeFormat());
						return data;
					}}
				}},";
				}
				else if (TypeConvertHelper.IsAutoNumericField(col.Type))
				{
					response += $@"{GetDatatableColIndentation()}{{ ""data"": ""{col.Name}"", ""sType"": ""num"", orderable:true }},";
				}
				else
				{
					response += $@"{GetDatatableColIndentation()}{{ ""data"": ""{col.Name}"", ""sType"": ""string"", orderable:true }},";
				}
			}
			return response;
		}

		public string GetDatatableColIndentation()
		{
			return $"{Environment.NewLine}\t\t\t\t";
		}

		public string GenRefreshTableFunc()
		{
			string response = $@"function refresh_Datatable() {{
		var table = $(""#{table.Name}Table"").DataTable();
		table.ajax.reload();
	}}";
			return response;
		}

		public string GenAddFunc()
		{
			string response = $@"function addBtnListener() {{
		InitAddUpdateSelects(function () {{
			//clear inputs or set defaults
			{GenAddFuncFields()}
			$(""#addBooksModalDiv"").find(""#Name"").val('');
			SetNumericVal($(""#addBooksModalDiv"").find(""#Page""), '');

			$(""#add{table.Name}ModalDiv"").find("".loader"").hide();
			$(""#add{table.Name}ModalDiv"").find("".modal-footer"").find(""button"").show();

			$(""#add{table.Name}ModalDiv"").attr(""openType"", ""0""); //add
			$(""#add{table.Name}ModalDiv"").find("".modal-title"").text('AddTitle');
			$(""#add{table.Name}ModalDiv"").modal('show');
		}});
	}}";
			return response;
		}
		public string GenAddFuncFields()
		{
			string response = $@"";
			foreach (var col in table.Columns)
			{
				if (TypeConvertHelper.IsDateField(col.Type))
				{
					response += $@"{GenAddFuncIndentation()}$(""#addt{table.Name}ModalDiv"").find(""#{col.Name}"").data(""DateTimePicker"").date(null);";
				}
				else if (TypeConvertHelper.IsAutoNumericField(col.Type))
				{
					response += $@"{GenAddFuncIndentation()}SetNumericVal($(""#add{table.Name}ModalDiv"").find(""#{col.Name}""), '');";
				}
				else
				{
					response += $@"{GenAddFuncIndentation()}$(""#add{table.Name}ModalDiv"").find(""#{col.Name}"").val('');";
				}
			}
			return response;
		}

		public string GenAddFuncIndentation()
		{
			return $"{Environment.NewLine}\t\t\t";
		}
		public string GenUpdateFunc()
		{
			string response = $@"function updateBtnListener() {{
		var table = $(""#{table.Name}Table"").DataTable();
		if (table.rows('.selected').data().length == 0) {{
			//showError('SelectRow');
			console.log('select row');
			return;
		}}
		var row = table.rows('.selected').data()[0];

		InitAddUpdateSelects(function () {{
			//set inputs
			{GenUpdateFuncFields()}

			$(""#addBooksModalDiv"").find("".loader"").hide();
			$(""#addBooksModalDiv"").find("".modal-footer"").find(""button"").show();

			$(""#addBooksModalDiv"").attr(""openType"", ""1""); //update
			$(""#addBooksModalDiv"").find("".modal-title"").text('UpdateTitle');
			$(""#addBooksModalDiv"").modal('show');
		}});
	}}";
			return response;
		}

		public string GenUpdateFuncFields()
		{
			string response = $@"";
			foreach (var col in table.Columns)
			{
				if (TypeConvertHelper.IsDateField(col.Type))
				{
					response += $@"{GenUpdateuncIndentation()}$(""#add{table.Name}ModalDiv"").find(""#{col.Name}"").data(""DateTimePicker"").date(DateMoment(row.{col.Name}));";
				}
				else if (TypeConvertHelper.IsAutoNumericField(col.Type))
				{
					response += $@"{GenUpdateuncIndentation()}SetNumericVal($(""#add{table.Name}ModalDiv"").find(""#{col.Name}""), row.{col.Name});";
				}
				else
				{
					response += $@"{GenUpdateuncIndentation()}$(""#add{table.Name}ModalDiv"").find(""#{col.Name}"").val(row.{col.Name});";
				}
			}
			return response;
		}
		public string GenUpdateuncIndentation()
		{
			return $"{Environment.NewLine}\t\t\t";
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
			string response = $@"function deleteBtnListener() {{
		var table = $(""#{table.Name}Table"").DataTable();
		if (table.rows('.selected').data().length == 0) {{
			alert('select row');
			return;
		}}
		var id = table.rows('.selected').data()[0].Id;

		ConfirmDial('DeleteRowConfirm', function () {{
			Send('@Url.Action(""Delete"", ""{table.Name}"")', ""POST"", {{ id: id }}, function (msg) {{
				alert('SuccessMessage');
				table.ajax.reload();
			}}, null);
		}}, null);
	}}";
			return response;
		}

		public string GenFieldFunc()
		{
			string response = $@"function GetField(fieldName){{
		return detailModal.find(`#${{fieldName}}`);
	}}";
			return response;
		}

		public string GenModalStartFunc()
		{
			string response = $@"function ModalProcessStart(){{
		detailModal.find("".loader"").show();
		detailModal.find("".modal-footer"").find(""button"").hide();
	}}";
			return response;
		}

		public string GenModalEndFunc()
		{
			string response = $@"function ModalProcessEnd(){{
		detailModal.find("".loader"").hide();
		detailModal.find("".modal-footer"").find(""button"").show();
	}}";
			return response;
		}

		public string GenAddEntityFunc()
		{
			string response = $@"function AddEntity() {{
		var url = '@Url.Action(""Add"", ""{table.Name}"")';

		ModalProcessStart();

		Send(url, ""POST"", {{ {TypeConvertHelper.FirstCharToLowerCase(table.Name)} : CreateObj() }}, function (msg) {{
			ModalProcessEnd();
			detailModal.modal('hide');
			//showSuccess('SuccessMessage');
			refresh_Datatable();
		}}, function () {{
			ModalProcessEnd()
		}});
	}}";
			return response;
		}
		public string GenUpdateEntityFunc()
		{
			string response = $@"function UpdateEntity() {{
		var url = '@Url.Action(""Update"", ""{table.Name}"")';

		ModalProcessStart();

		Send(url, ""POST"", {{ {TypeConvertHelper.FirstCharToLowerCase(table.Name)} : CreateObj() }}, function (msg) {{
			ModalProcessEnd();
			detailModal.modal('hide');
			//showSuccess('SuccessMessage');
			refresh_Datatable();
		}}, function () {{
			ModalProcessEnd()
		}});
	}}";
			return response;
		}

		public string Build()
		{
			return content;
		}
	}
}
