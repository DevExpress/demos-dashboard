using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using DevExpress.AspNetCore;
using DevExpress.DashboardAspNetCore;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
using DevExpress.Security.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Globalization;
using System.IO;
using DashboardMainDemo;
using System.Runtime.InteropServices;
using DevExpress.Data;

namespace DevExpress.Dashboard.BlazorServerDemo {
    public class Startup {
        public Startup(IConfiguration configuration, IWebHostEnvironment hostingEnvironment) {
            Configuration = configuration;
            Env = hostingEnvironment;

            var dataDirectory = Path.Combine(hostingEnvironment.ContentRootPath, "App_Data");
            AppDomain.CurrentDomain.SetData("DataDirectory", dataDirectory);

            var cultureInfo = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

            AccessSettings.DataResources.SetRules(
                DirectoryAccessRule.Allow(dataDirectory, Path.Combine(hostingEnvironment.WebRootPath, "Content")),
                UrlAccessRule.Deny());
            AccessSettings.StaticResources.SetRules(
                new DirectoryAccessRule(AccessPermission.Allow, new string[] { hostingEnvironment.WebRootPath }),
                UrlAccessRule.Deny());
            AsyncDownloadPolicy.SuppressAll();

            DashboardExportSettings.CompatibilityMode = DashboardExportCompatibilityMode.Restricted;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services) {
            SetupSkiaDrawingEngine();
            services.AddRazorPages();
            services.AddServerSideBlazor();

            services
                .AddResponseCompression()
                .AddDistributedMemoryCache()
                .AddSession()
                .AddDevExpressControls()
                .AddControllersWithViews();

            services.AddScoped((IServiceProvider serviceProvider) => {
                var configurator = new DashboardConfigurator();
                configurator.SetDashboardStorage(serviceProvider.GetService<SessionDashboardStorage>());
                //configurator.SetDashboardStorage(new DashboardFileStorage(Path.Combine(Env.ContentRootPath, "App_Data", "Dashboards"))); // Uncomment this line to use the App_Data/Dashboards folder to store dashboards.

                DataSourceInMemoryStorage dataSourceStorage = new DataSourceInMemoryStorage();
                dataSourceStorage.RegisterDataSource(DataSourceGenerator.CreateNWindDataSource().SaveToXml());
                configurator.SetDataSourceStorage(dataSourceStorage);
                configurator.SetConnectionStringsProvider(serviceProvider.GetService<SessionConnectionStringsStorage>());
                configurator.CustomExport += (s, e) => { 
                    ChartLineOptionsExtension.UpdateExportControl(e); 
                };
                configurator.DataLoading += (s, e) => {
                    DataLoader.LoadData(e);
                };
                return configurator;
            });

            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddTransient<SessionDashboardStorage>();
            services.AddTransient<SessionConnectionStringsStorage>();
        }
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env) {
            if(env.IsDevelopment()) {
                app.UseDeveloperExceptionPage();
            } else {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStaticFiles();

            app.UseRouting();
            app.UseResponseCompression();
            app.UseSession();
            app.UseDevExpressControls();

            app.UseEndpoints(endpoints => {
                endpoints.MapDashboardRoute("dashboardControl", "DefaultDashboard");
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }

        void SetupSkiaDrawingEngine() {
            if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
                DevExpress.Drawing.Settings.DrawingEngine = DevExpress.Drawing.DrawingEngine.Skia;
            }
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment Env { get; }
    }
}
