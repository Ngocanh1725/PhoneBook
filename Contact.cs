using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook
{
    internal class Contact : Entity
    {
        private string _name;
        private string _phone;
        private string _email;
        private string[] _tags; // Mảng chứa các tag
        private int _tagCount; // Số lượng tag thực tế đang có

        public Contact(int id, int maxTag)
            : base(id)
        {
            _tagCount = 0;
            _name = "";
            _email = "";
            _phone = "";
            _tags = new string[maxTag];
        }

        // --- Getters ---
        public string GetName() => _name;
        public string GetPhone() => _phone;
        public string GetEmail() => _email;
        public int GetTagCount() => _tagCount;
        public string[] GetTags() => _tags;

        // --- Setters with Validation ---

        public void SetName(string name)
        {
            string cleanName = TrimSafe(name);
            if (cleanName.Length == 0)
                throw new Exception("Lỗi: Tên không được để trống.");
            _name = cleanName;
        }

        public void SetPhone(string phone)
        {
            string cleanPhone = TrimSafe(phone);
            if (!ValidatePhone(cleanPhone))
                throw new Exception("Lỗi: Số điện thoại không hợp lệ (10-12 số, không có chữ, có thể bắt đầu bằng +).");
            _phone = cleanPhone;
        }

        public void SetEmail(string email)
        {
            string cleanEmail = TrimSafe(email);
            // Email có thể rỗng
            if (cleanEmail.Length > 0 && !ValidateEmail(cleanEmail))
                throw new Exception("Lỗi: Email không đúng định dạng (phải có @ và dấu . sau @).");
            _email = cleanEmail;
        }

        public void SetTags(string tagInput)
        {
            // Reset tags
            _tagCount = 0;
            for (int i = 0; i < _tags.Length; i++) _tags[i] = null;

            if (string.IsNullOrEmpty(tagInput)) return;

            string[] rawTags = tagInput.Split(',');
            foreach (var item in rawTags)
            {
                AddTag(item);
            }
        }

        private void AddTag(string tag)
        {
            if (_tagCount >= _tags.Length) return; // Đầy bộ nhớ tag

            string cleanTag = TrimSafe(tag);
            if (string.IsNullOrEmpty(cleanTag)) return;

            // Kiểm tra trùng tag trong chính contact này
            for (int i = 0; i < _tagCount; i++)
            {
                if (_tags[i].ToLower() == cleanTag.ToLower())
                    return; // Đã tồn tại
            }

            _tags[_tagCount] = cleanTag;
            _tagCount++;
        }

        // --- Helpers & Validation (Manual logic) ---

        private string TrimSafe(string s)
        {
            if (s == null) return "";
            return s.Trim();
        }

        private bool ValidatePhone(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            if (s.Length < 10 || s.Length > 12) return false;

            int start = 0;
            if (s[0] == '+') start = 1;

            for (int i = start; i < s.Length; i++)
            {
                if (s[i] < '0' || s[i] > '9') return false; // Không phải số
            }
            return true;
        }

        private bool ValidateEmail(string s)
        {
            int atIndex = -1;
            int dotIndex = -1;

            // Tìm @ đầu tiên
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '@')
                {
                    atIndex = i;
                    break;
                }
            }

            if (atIndex <= 0) return false; // Không có @ hoặc @ ở đầu

            // Tìm dấu . sau @
            for (int i = atIndex + 1; i < s.Length; i++)
            {
                if (s[i] == '.')
                {
                    dotIndex = i;
                }
            }

            // Phải có dấu chấm và dấu chấm không được ở cuối cùng
            if (dotIndex > atIndex && dotIndex < s.Length - 1) return true;

            return false;
        }

        // --- Polymorphism (Override) ---

        // F3: Tìm kiếm theo từ khóa
        public override bool Matches(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return true;

            string lowerKey = keyword.ToLower();

            // Kiểm tra Name, Phone, Email
            if (_name.ToLower().Contains(lowerKey)) return true;
            if (_phone.Contains(lowerKey)) return true;
            if (_email.ToLower().Contains(lowerKey)) return true;

            // Kiểm tra Tags
            for (int i = 0; i < _tagCount; i++)
            {
                if (_tags[i].ToLower().Contains(lowerKey)) return true;
            }

            return false;
        }

        public bool HasTag(string exactTag)
        {
            if (string.IsNullOrEmpty(exactTag)) return false;
            string lowerTag = exactTag.Trim().ToLower();

            for (int i = 0; i < _tagCount; i++)
            {
                if (_tags[i].ToLower() == lowerTag) return true;
            }
            return false;
        }

        // F2: Hiển thị
        public override void DisplayString()
        {
            string tagStr = "";
            for (int i = 0; i < _tagCount; i++)
            {
                tagStr += _tags[i];
                if (i < _tagCount - 1) tagStr += ", ";
            }

            Console.WriteLine($"ID={GetId()} | {_name} | {_phone} | {_email} | Tags: {tagStr}");
        }
    }
}
