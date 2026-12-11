<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Text;

namespace LibaryTest
{
    internal class TestBase
    {
=======
﻿using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using ShopTARpe25.ApplicationServices.Services;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;

namespace ShopTARpe25.LibaryTest
{
    // Ühine baasklass testidele, mis seadistab igale testile eraldatud mälupõhise andmebaasi ja teenused
    public abstract class TestBase
    {
        protected IServiceProvider ServiceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        public virtual void SetupServices(IServiceCollection services)
        {
            // Registreerime raamatukogu teenuse
            services.AddScoped<ILibaryServices, LibaryServices>();

            // Seadistame igale testile täiesti eraldatud ja unikaalse mälupõhise andmebaasi
            services.AddDbContext<ShopTARpe25Context>(x =>
            {
                // Guid.NewGuid() tagab, et iga test saab täiesti tühja andmebaasi ega sega teisi teste
                x.UseInMemoryDatabase(Guid.NewGuid().ToString());
                x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });
        }

        protected T Svc<T>()
        {
            return ServiceProvider.GetService<T>();
        }
>>>>>>> d1eaad466b8ff78c7fb0f94c5c9200a6a4b6ee4e
    }
}
