/*
 * Ho ten sinh vien: Nguyen Nghia Nhan
 * Ma sinh vien: 2123110146
 * Mo ta: Bai 4 (Tiet 4) - Chuong trinh mo phong tru kho & kiem chung co che Rollback cua SqlTransaction (ACID)
 */
using System;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises {
    public static class Bai4_MoPhongTransaction_Rollback {
        public static void Run(string connString) {
            Console.WriteLine("\n=== BÀI 4 (TIẾT 4): THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION & ROLLBACK ===");

            using (SqlConnection connection = new SqlConnection(connString)) {
                connection.Open();

                // Hiển thị tồn kho SP 1 trước khi bắt đầu Transaction
                int stockBefore = 0;
                using (SqlCommand cmdBefore = new SqlCommand("SELECT StockQuantity FROM Products WHERE ProductId = 1", connection)) {
                    stockBefore = Convert.ToInt32(cmdBefore.ExecuteScalar());
                    Console.WriteLine($"-> Tồn kho SP ID = 1 TRƯỚC giao dịch: {stockBefore}");
                }

                // 1. Khởi tạo Transaction
                SqlTransaction transaction = connection.BeginTransaction();

                try {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch...");

                    // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction)) {
                        cmd1.Parameters.AddWithValue("@Qty", 5);
                        cmd1.Parameters.AddWithValue("@Id", 1);
                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã trừ 5 đơn vị tồn kho SP 1 (Số dòng tác động: {r1}).");
                    }

                    // 3. Thao tác 2: Cố tình gây lỗi giả lập hết kho ở mặt hàng thứ 2
                    Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");
                    bool isInventoryShortage = true;
                    if (isInventoryShortage) {
                        throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                    }

                    // 4. Nếu không có lỗi thì mới Commit
                    transaction.Commit();
                    Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                } catch (Exception ex) {
                    // 5. Khi bắt được lỗi -> Lập tức Rollback
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    transaction.Rollback();
                    Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                    Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP 1 không bị trừ!");
                }

                // Kiểm chứng lại tồn kho SP 1 sau Rollback
                using (SqlCommand cmdAfter = new SqlCommand("SELECT StockQuantity FROM Products WHERE ProductId = 1", connection)) {
                    int stockAfter = Convert.ToInt32(cmdAfter.ExecuteScalar());
                    Console.WriteLine($"-> Tồn kho SP ID = 1 SAU Rollback: {stockAfter} (Nguyên vẹn như ban đầu: {stockBefore == stockAfter})");
                }
            }
        }
    }
}
