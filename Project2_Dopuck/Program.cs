using VendingFranchiser.Forms;

namespace VendingFranchiser
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());  // ← должно быть LoginForm
        }
    }
}