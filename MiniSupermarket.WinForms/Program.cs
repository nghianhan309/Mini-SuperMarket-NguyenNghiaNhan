namespace MiniSupermarket.WinForms {
    internal static class Program {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            ApplicationConfiguration.Initialize();
            // Khởi chạy màn hình Đăng nhập (FormLogin) đầu tiên để xác thực JWT
            Application.Run(new FormLogin());
        }
    }
}
