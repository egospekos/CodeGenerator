using CMA_CodeGenerator.Builder.ViewBuilders.Abstract;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMA_CodeGenerator.Builder.ViewBuilders
{
	public class HTMLBuilder: IHTMLBuilder
	{
		string content;
		DatabaseTable table;
		public HTMLBuilder(DatabaseTable table)
		{
			this.table = table;
			content = "";
			content +=
				$@"<div class=""box box-primary"">
	<div class=""box-header with-border"">
		<h3 class=""box-title"">{table.Name}.SubTitle</h3>
	</div><!-- /.box-header -->
	<div class=""box-body"">
		<div class=""row"">
			<div class=""col-md-6"">
			</div>
			<div class=""col-md-6 text-right"">
				<div class=""btn-group"" style=""margin-bottom:10px"">
					{GenerateTableButtons()}
				</div>
			</div>
		</div>
		<table id=""baseTable"" class=""table table-striped table-bordered"" cellspacing=""0"" style=""width: 100%"">
			<thead>
				<tr>{GenerateTableColumns()}
				</tr>
			</thead>
			<tbody></tbody>
		</table>
		<div id=""detailModalDiv"" class=""modal fade"" role=""dialog"" tabindex='-1'>
			<div class=""modal-dialog "">
				<div class=""modal-content"">
					<div class=""modal-header alert alert-info "">
						<h4 class=""modal-title""></h4>
						<button type=""button"" class=""close"" data-bs-dismiss=""modal"">&times;</button>
					</div>
					<div class=""modal-body"">
						<form class=""form-horizontal"" role=""form"">{GenerateFormInputs()}
						</form>
					</div>
					<div class=""modal-footer"">
						{GenerateAddModalFooter()}
					</div>
				</div>
			</div>
		</div>
	</div><!-- /.box-body -->
	<div class=""box-footer"">
	</div><!-- box-footer -->
</div>";
		}
		public string Build()
		{
			return content;
		}

		public string GenerateTableButtons()
		{
			string response = $@"<button type=""button"" class=""btn btn-primary btn-flat"" onclick=""refresh_Datatable()""><span class=""glyphicon glyphicon-refresh""></span><span class=""hidden-xs"">@Localize(""RefreshBtn"")</span></button>
					<button type=""button"" class=""btn btn-primary btn-flat"" onclick=""addBtnListener()""><span class=""glyphicon glyphicon-plus-sign""></span><span class=""hidden-xs"">@Localize(""AddBtn"")</span></button>
					<button type=""button"" class=""btn btn-primary btn-flat"" onclick=""updateBtnListener()""><span class=""glyphicon glyphicon-edit""></span><span class=""hidden-xs"">@Localize(""UpdateBtn"")</span></button>
					<button type=""button"" class=""btn btn-primary btn-flat"" onclick=""deleteBtnListener()""><span class=""glyphicon glyphicon-remove-sign""></span><span class=""hidden-xs"">@Localize(""DeleteBtn"")</span></button>";
			return response;
		}
		public string GenerateTableColumns()
		{

			string response = "";
			int priority = 1;
			foreach (var column in table.Columns)
			{
				response += $@"{GetColumnIndentation()}<th data-priority=""{priority++}"">@Localize(""{table.Name}.{column.Name}"")</th>";
			}
			return response;
		}

		public string GenerateFormInputs()
		{
			string response = "";
			foreach (var col in table.Columns)
			{
				//maxlength gelecek
				response += $@"{GetFormIndentation()}<div class=""form-group"" >
								<label class=""col-sm-5 control-label"" for=""{col.Name}"">@Localize(""{table.Name}.{col.Name}"")</label>
								<div class=""col-sm-7"">
									<div class=""input-group"">
										<span class=""input-group-addon""><i class=""fa fa-info""></i></span>
										<input type=""text"" class=""form-control"" id=""{col.Name}"" placeholder=""@Localize(""{table.Name}.{col.Name}"")"" />
									</div>
								</div>
							</div>";
			}
			return response;
		}

		public string GenerateAddModalFooter()
		{
			string response = $@"<button type=""button"" class=""btn btn-default btn-danger pull-right"" data-bs-dismiss=""modal""><span class=""glyphicon glyphicon-remove-sign""></span>@Localize(""CloseBtn"")</button>
						<button type=""button"" class=""btn btn-default btn-success pull-right"" style=""margin-right: 5px;""><span class=""glyphicon glyphicon-ok-sign""></span>@Localize(""SaveBtn"")</button>
						<div class=""loader pull-right"" style=""display: none;"">
							<i class=""fa fa-spinner fa-spin fa-1x fa-fw""></i>
							<span>@Localize(""Yukleniyor..."")</span>
						</div>";
			return response;
		}

		public string GetFormIndentation()
		{
			return $"{Environment.NewLine}\t\t\t\t\t\t\t";
		}

		public string GetColumnIndentation()
		{
			return $"{Environment.NewLine}\t\t\t\t\t";
		}
	}
}
