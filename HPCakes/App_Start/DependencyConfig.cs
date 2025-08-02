using Autofac;
using Autofac.Integration.Mvc;
using HPCakes.Models;
using HPCakes.Repositories;
using HPCakes.Service.ProductsPagination;
using System;
using System.Data.Entity;
using System.Web.Mvc;

namespace HPCakes.App_Start
{
    public class DependencyConfig
    {
        public static void RegisterDependencies()
        {
            var builder = new ContainerBuilder();

            // Đăng ký cakeshopEntities (mỗi request tạo mới)
            builder.RegisterType<cakeshopEntities>()
                .As<DbContext>()
                .InstancePerLifetimeScope();

            // Đăng ký RealProductPagination (mỗi request tạo mới)
            builder.RegisterType<RealProductPagination>()
                   .AsSelf()
                   .InstancePerLifetimeScope();

            // Đăng ký ProxyProductPagination (singleton)
            builder.RegisterType<ProxyProductPagination>()
                   .As<IProductService>() // Nếu ProxyProductPagination triển khai IProductService
                   .SingleInstance();

            // Đăng ký controller
            builder.RegisterControllers(typeof(MvcApplication).Assembly);

            // Xây dựng container
            var container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
        }
    }
}
