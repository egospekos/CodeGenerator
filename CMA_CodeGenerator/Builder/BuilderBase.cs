using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMA_CodeGenerator.Builder.ViewBuilders;

namespace CMA_CodeGenerator.Builder
{

    public class BuilderBase
    {
        EntityBuilder entityBuilder;
        RepositoryBuilder repositoryBuilder;
        IRepositoryBuilder IrepositoryBuilder;
		ServiceBuilder serviceBuilder;
        IServiceBuilder IserviceBuilder;
        ControllerBuilder controllerBuilder;
        ViewBuilder viewBuilder;
        public BuilderBase() {
            Configuration? configs;
			using (StreamReader r = new StreamReader("config.json"))
			{
				string json = r.ReadToEnd();
				//List<Item> items = JsonConvert.DeserializeObject<List<Item>>(json);
				configs = JsonSerializer.Deserialize<Configuration>(json);
			}
			if(configs is not null)
            {
				entityBuilder = new EntityBuilder(configs.entityFolder);
				repositoryBuilder = new RepositoryBuilder(configs.repositoryFolder);
				IrepositoryBuilder = new IRepositoryBuilder(configs.IrepositoryFolder);
				serviceBuilder = new ServiceBuilder(configs.serviceFolder);
				IserviceBuilder = new IServiceBuilder(configs.IserviceFolder);
				controllerBuilder = new ControllerBuilder(configs.controllerFolder);
				viewBuilder = new ViewBuilder(configs.entityFolder,configs.layoutPagePath);
			}
			
        }


        public void AddEntity(DatabaseTable table)
        {
			entityBuilder.AddTable(table);
        }

        public void AddRepository(DatabaseTable table)
        {
            repositoryBuilder.AddTable(table);
        }

		public void AddIRepository(DatabaseTable table)
		{
			IrepositoryBuilder.AddTable(table);
		}

		public void AddView(DatabaseTable table)
        {
            viewBuilder.AddTable(table);
        }

		public void AddService(DatabaseTable table)
		{
			serviceBuilder.AddTable(table);
		}
		public void AddIService(DatabaseTable table)
		{
			IserviceBuilder.AddTable(table);
		}
		public void AddController(DatabaseTable table)
		{
			controllerBuilder.AddTable(table);
		}

		public void Build()
        {
			entityBuilder.Build();
            //IrepositoryBuilder.Build();
            //repositoryBuilder.Build();
            //IserviceBuilder.Build();
            //serviceBuilder.Build();
            //controllerBuilder.Build();
            //viewBuilder.Build();

		}
    }
}
