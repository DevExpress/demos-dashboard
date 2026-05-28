using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using DevExpress.AspNetCore;
using DevExpress.DashboardAspNetCore;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
using DevExpress.Security.Resources;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace DashboardMainDemo {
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
            DevExpress.Data.AsyncDownloadPolicy.SuppressAll();

            DashboardExportSettings.CompatibilityMode = DashboardExportCompatibilityMode.Restricted;
        }

        public IWebHostEnvironment Env { get; }
        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services) {
            SetupSkiaDrawingEngine();
            services
                .AddResponseCompression()
                .AddDistributedMemoryCache()
                .AddSession()
                .AddDevExpressControls()
                .AddControllersWithViews();

            services.AddScoped<DashboardConfigurator>((IServiceProvider serviceProvider) => {
                DashboardConfigurator configurator = new DashboardConfigurator();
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
            services.AddScoped<SessionDashboardStorage>();
            services.AddScoped<SessionConnectionStringsStorage>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env) {
            if (env.IsDevelopment()) {
                app.UseDeveloperExceptionPage();
            }
            else {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            
            app.UseResponseCompression();
            app.UseStaticFiles();
            app.UseSession();
            app.UseDevExpressControls();
            app.UseRouting();
            app.UseEndpoints(endpoints => {
                endpoints.MapDashboardRoute("dashboardControl", "DefaultDashboard");
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
        void SetupSkiaDrawingEngine() {
            if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
                DevExpress.Drawing.Settings.DrawingEngine = DevExpress.Drawing.DrawingEngine.Skia;
            }
        }
    }
}
