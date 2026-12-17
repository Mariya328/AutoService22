using Unity;
using AutoService22.Repositories;

namespace AutoService22.WinForms
{
    public static class DependencyContainer
    {
        public static IUnityContainer Create()
        {
            var container = new UnityContainer();

            container.RegisterSingleton<IMechanicRepository, MechanicRepositoryStub>();
            container.RegisterSingleton<IWorkTypeRepository, WorkTypeRepositoryStub>();
            container.RegisterSingleton<IOrderRepository, OrderRepositoryStub>();

            return container;
        }
    }
}