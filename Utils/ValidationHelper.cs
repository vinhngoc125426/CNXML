using System.Text.RegularExpressions;

namespace QuanLyCuaHangTraiCay.Utils
{
    public static class ValidationHelper
    {
        // 9 đến 11 chữ số
        public static bool IsPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            return Regex.IsMatch(phone.Trim(), @"^[0-9]{9,11}$");
        }

        // Email hợp lệ có ký tự @ và dấu chấm
        public static bool IsEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}