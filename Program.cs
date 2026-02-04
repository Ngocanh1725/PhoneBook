using System;
using System.Text;

namespace PhoneBook
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Hỗ trợ hiển thị tiếng Việt (nếu console hỗ trợ)
            Console.OutputEncoding = Encoding.UTF8;

            // Khởi tạo repo: tối đa 100 contact, mỗi contact tối đa 5 tags
            ContactRepository repo = new ContactRepository(100, 5);

            // Dữ liệu mẫu (theo đề bài)
            SeedData(repo);

            while (true)
            {
                Console.WriteLine("\n================ SMART PHONEBOOK ================");
                Console.WriteLine("1. Thêm liên hệ mới (F1)");
                Console.WriteLine("2. Hiển thị danh sách (F2)");
                Console.WriteLine("3. Tìm kiếm theo từ khóa (F3)");
                Console.WriteLine("4. Sửa liên hệ (F4)");
                Console.WriteLine("5. Xóa liên hệ (F5)");
                Console.WriteLine("6. Lọc theo Tag (F6)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DoAddContact(repo);
                            break;
                        case "2":
                            repo.PrintAll();
                            break;
                        case "3":
                            Console.Write("Nhập từ khóa tìm kiếm: ");
                            string kw = Console.ReadLine();
                            repo.Search(kw);
                            break;
                        case "4":
                            DoUpdateContact(repo);
                            break;
                        case "5":
                            Console.Write("Nhập ID cần xóa: ");
                            if (int.TryParse(Console.ReadLine(), out int delId))
                                repo.Delete(delId);
                            else
                                Console.WriteLine("ID không hợp lệ.");
                            break;
                        case "6":
                            Console.Write("Nhập tag cần lọc: ");
                            string tag = Console.ReadLine();
                            repo.FilterByTag(tag);
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Chức năng không tồn tại.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("LỖI HỆ THỐNG: " + ex.Message);
                }
            }
        }

        static void DoAddContact(ContactRepository repo)
        {
            try
            {
                // Tạo contact rỗng để lấy ID tiếp theo
                Contact c = repo.CreateEmptyContact();

                Console.Write("Nhập Tên (bắt buộc): ");
                c.SetName(Console.ReadLine());

                Console.Write("Nhập SĐT (bắt buộc, duy nhất): ");
                c.SetPhone(Console.ReadLine());

                Console.Write("Nhập Email (có thể để trống): ");
                c.SetEmail(Console.ReadLine());

                Console.Write("Nhập Tags (cách nhau bởi dấu phẩy, vd: ban-be, gia-dinh): ");
                c.SetTags(Console.ReadLine());

                // Thêm vào repo (sẽ kiểm tra trùng SĐT tại đây)
                repo.Add(c);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("(Thêm mới thất bại)");
            }
        }

        static void DoUpdateContact(ContactRepository repo)
        {
            Console.Write("Nhập ID cần sửa: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID sai định dạng.");
                return;
            }

            Contact c = repo.FindById(id);
            if (c == null)
            {
                Console.WriteLine("Không tìm thấy liên hệ có ID = " + id);
                return;
            }

            Console.WriteLine($"Đang sửa: {c.GetName()} (Enter để giữ nguyên)");

            // Sửa tên
            Console.Write("Tên mới: ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                try { c.SetName(newName); } catch (Exception e) { Console.WriteLine(e.Message); }
            }

            // Sửa Email
            Console.Write("Email mới: ");
            string newEmail = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newEmail))
            {
                try { c.SetEmail(newEmail); } catch (Exception e) { Console.WriteLine(e.Message); }
            }

            // Sửa Tags
            Console.Write("Bạn có muốn sửa Tags không? (y/n): ");
            string confirm = Console.ReadLine();
            if (confirm.ToLower() == "y")
            {
                Console.Write("Nhập bộ Tags mới (ghi đè cũ): ");
                c.SetTags(Console.ReadLine());
            }

            Console.WriteLine("-> Cập nhật hoàn tất.");
        }

        static void SeedData(ContactRepository repo)
        {
            try
            {
                Contact c1 = repo.CreateEmptyContact();
                c1.SetName("Tran Thi B");
                c1.SetPhone("+84912345678");
                c1.SetEmail("b@gmail.com");
                c1.SetTags("cong-viec, ban, gia-dinh");
                repo.Add(c1);

                Contact c2 = repo.CreateEmptyContact();
                c2.SetName("Nguyen Van A");
                c2.SetPhone("0987654321");
                c2.SetTags("ban-be");
                repo.Add(c2);
            }
            catch { }
        }
    }
}