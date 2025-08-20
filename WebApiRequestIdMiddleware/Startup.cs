using Microsoft.AspNetCore.HttpLogging;
using WebApiRequestIdMiddleware.Filters;
using WebApiRequestIdMiddleware.Middleware;

#if DEBUG
using NSwag.Generation.Processors.Contexts;
using NSwag.Generation.Processors;
#else
#endif

namespace WebApiRequestIdMiddleware
{
#if DEBUG
    public class ControllerFilterProcessor : IOperationProcessor
    {
        public bool Process(OperationProcessorContext context)
        {
            Console.WriteLine("[NSWAG] CONTROLLER " + context.ControllerType.Name + " " + context.MethodInfo.Name);

            // Optional: temporarily skip controllers you know or suspect to have issues
            switch (context.ControllerType.Name)
            {
                // skip 
                case "SomeController":
                     return false;
                default:
                    break;
            }

            return true;
        }
    }
#else
#endif
    public class Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {

        public IConfiguration Configuration { get; } = configuration;
        public IWebHostEnvironment Environment { get; } = environment;

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddApplicationInsightsTelemetry();
            services.AddHttpLogging(options =>
            {
                options.LoggingFields = HttpLoggingFields.All;
                options.CombineLogs = true;
            });

            services.AddControllers(options =>
            {
                options.Filters.Add<ExceptionFilter>();
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
#if DEBUG
            services.AddOpenApiDocument((configure, sp) =>
            {
                configure.Title = "BlogAngular API";
                configure.OperationProcessors.Insert(0, new ControllerFilterProcessor());
            });
#endif
        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //return builder.UseMiddleware<RequestIdMiddleware>();
            app.UseRequestId();

            app.UseHttpLogging();

            // Configure the HTTP request pipeline.
            if (env.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();

            app.UseAuthorization();
 
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
