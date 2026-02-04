using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook
{
    internal class Entity // Lớp cha
    {
        private int _id; // Private field, tính đóng gói

        // protected: chỉ cho phép truy cập trong lớp kế thừa
        protected Entity(int id)
        {
            _id = id;
        }

        public int GetId() // Public Getter
        {
            return _id;
        }

        // Phương thức ảo để lớp con ghi đè (Tính đa hình)
        public virtual void DisplayString()
        {
            Console.WriteLine("Entity ID: " + _id);
        }

        // Phương thức ảo kiểm tra khớp từ khóa
        public virtual bool Matches(string keyword)
        {
            return false;
        }
    }
}
