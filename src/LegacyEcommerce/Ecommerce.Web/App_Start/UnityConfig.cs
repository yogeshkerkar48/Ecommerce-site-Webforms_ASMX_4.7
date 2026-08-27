using Unity;

namespace Ecommerce.Web
{
    // Web Forms has no built-in dependency resolver (unlike MVC's DependencyResolver).
    // We build the Unity container once at startup and expose it statically so a
    // shared BasePage can resolve services for each .aspx page / user control.
    //
    // ASMX migration: the app no longer resolves local catalog/cart/checkout
    // services — all data flows through Infrastructure/Asmx (AsmxApi/AsmxCart)
    // to the ASMX backend on port 51000. The container stays (empty) because
    // BasePage/BaseControl still call BuildUp for [Dependency] properties and
    // the app-level services (Identity managers) come from the OWIN context.
    public static class UnityConfig
    {
        public static IUnityContainer Container { get; private set; }

        public static void RegisterComponents()
        {
            Container = new UnityContainer();
        }
    }
}
