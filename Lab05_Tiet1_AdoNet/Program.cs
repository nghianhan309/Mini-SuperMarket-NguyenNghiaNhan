/*
 * Ho ten sinh vien: Nguyen Nghia Nhan
 * Ma sinh vien: 2123110146
 * Mo ta: Menu dieu huong thuc hanh ADO.NET Buoi 5 (Tiet 1 & Tiet 4)
 */
using System;
using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string connString = "Server=localhost;Database=NguyenNghiaNhan_KitchenExpressDb;Trusted_Connection=True;TrustServerCertificate=True;";

while (true) {
    Console.WriteLine("\n===================================================================");
    Console.WriteLine("  THỰC HÀNH ADO.NET - BUỔI 5 (KITCHEN EXPRESS - NGUYỄN NGHĨA NHÂN)");
    Console.WriteLine("===================================================================");
    Console.WriteLine("1. Bài 1 (Tiết 1): Đếm tổng sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2 (Tiết 1): Cập nhật tồn kho an toàn (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3 (Tiết 1): Đọc danh sách sản phẩm (SqlDataReader)");
    Console.WriteLine("4. Bài 4 (Tiết 4): Mô phỏng SqlTransaction & Rollback (Chuẩn ACID)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    string? choice = Console.ReadLine()?.Trim();
    switch (choice) {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "4": Bai4_MoPhongTransaction_Rollback.Run(connString); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}
