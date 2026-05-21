using APP_LogisticadeTransporte_MAUI.Views;

namespace APP_LogisticadeTransporte_MAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute("ViajeDetailPage", typeof(ViajeDetailPage));
            Routing.RegisterRoute("ViajeEditPage", typeof(ViajeEditPage));
            Routing.RegisterRoute("ParadaEditPage", typeof(ParadaEditPage));
        }
    }
}
