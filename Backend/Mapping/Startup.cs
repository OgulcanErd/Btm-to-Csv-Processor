using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mapping.Strategies;
using Mapping.Interfaces;
using Mapping.Factory;
using Mapping.Services;

namespace Mapping
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // Tüm servisleri DI container'a burada ekliyoruz
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularClient", builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                           .AllowAnyHeader()
                           .AllowAnyMethod();
                });
            });

            // Strategy'ler
            services.AddScoped<TrimLeftStrategy>();
            services.AddScoped<TrimRightStrategy>();
            services.AddScoped<SizeStrategy>();
            services.AddTransient<LogicalNotStrategy>();
            services.AddTransient<StringRightStrategy>();
            services.AddTransient<StringLeftStrategy>();
            services.AddTransient<StringConcatenateStrategy>();
            services.AddTransient<UppercaseStrategy>();
            services.AddTransient<StringExtractStrategy>();
            services.AddTransient<IntegerStrategy>();
            services.AddTransient<RoundStrategy>();
            services.AddTransient<isDateValidStrategy>();
            services.AddTransient<CumulativeSumStrategy>();
            services.AddTransient<RecordCountStrategy>();

            // Factory
            services.AddScoped<IAccountStrategyFactory, AccountStrategyFactory>();

            // Business logic koordinatörü
            services.AddScoped<AccountProcessor>();
        }

        // Middleware pipeline
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage(); // hata detaylarýný geliþtiriciye göster
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts(); // production için HSTS
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseCors("AllowAngularClient");

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                // Default route
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
