using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook
{
    internal class ContactRepository
    {
        private Contact[] _contactArr; // Mảng chứa danh bạ
        private int _count;            // Số lượng hiện tại
        private int _nextId;           // ID tự tăng
        private int _maxTagsPerContact;

        public ContactRepository(int maxContacts, int maxTagsPerContact)
        {
            _contactArr = new Contact[maxContacts];
            _count = 0;
            _nextId = 1;
            _maxTagsPerContact = maxTagsPerContact;
        }

        // Factory method: Tạo đối tượng rỗng (chưa add vào mảng)
        public Contact CreateEmptyContact()
        {
            return new Contact(_nextId, _maxTagsPerContact);
        }

        // F1: Thêm mới
        public void Add(Contact contact)
        {
            if (_count >= _contactArr.Length)
            {
                throw new Exception("Lỗi: Danh bạ đã đầy!");
            }

            // Kiểm tra trùng SĐT trong danh sách hiện có
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].GetPhone() == contact.GetPhone())
                    throw new Exception($"Lỗi: Số điện thoại {contact.GetPhone()} đã tồn tại!");
            }

            _contactArr[_count] = contact;
            _count++;
            _nextId++; // Chỉ tăng ID khi add thành công
            Console.WriteLine("-> Thêm mới thành công!");
        }

        // F2: In tất cả
        public void PrintAll()
        {
            Console.WriteLine($"--- Danh sách ({_count} liên hệ) ---");
            if (_count == 0)
            {
                Console.WriteLine("(Trống)");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                _contactArr[i].DisplayString();
            }
        }

        // F3: Tìm kiếm
        public void Search(string keyword)
        {
            Console.WriteLine($"--- Kết quả tìm kiếm: '{keyword}' ---");
            bool found = false;
            for (int i = 0; i < _count; i++)
            {
                // Gọi hàm Matches (đa hình) của Contact
                if (_contactArr[i].Matches(keyword))
                {
                    _contactArr[i].DisplayString();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("(Không tìm thấy)");
        }

        public Contact FindById(int id)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].GetId() == id)
                    return _contactArr[i];
            }
            return null;
        }

        // F5: Xóa và dồn mảng
        public void Delete(int id)
        {
            int index = -1;
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].GetId() == id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Lỗi: Không tìm thấy ID để xóa.");
                return;
            }

            // Dồn mảng (Shift Left)
            for (int i = index; i < _count - 1; i++)
            {
                _contactArr[i] = _contactArr[i + 1];
            }

            _contactArr[_count - 1] = null; // Xóa phần tử cuối thừa
            _count--;
            Console.WriteLine("-> Đã xóa thành công.");
        }

        // F6: Lọc theo Tag
        public void FilterByTag(string tag)
        {
            Console.WriteLine($"--- Lọc theo tag: '{tag}' ---");
            bool found = false;
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].HasTag(tag))
                {
                    _contactArr[i].DisplayString();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("(Không có kết quả)");
        }
    }
}