using QLCuaHangXeMay.Forms;

namespace QLCuaHangXeMay;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            using var frmLogin = new FrmDangNhap();
            if (frmLogin.ShowDialog() != DialogResult.OK)
                break;

            using var frmMain = new FrmMain();
            Application.Run(frmMain);

            if (!frmMain.IsLogoutRequested)
                break;
        }
    }
}
