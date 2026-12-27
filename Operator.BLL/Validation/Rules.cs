using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Operator.BLL.Validation
{
    internal static class Rules
    {
        public static string Text(string value, int max)
        {
            string s = (value ?? "").Trim();
            if (s.Length == 0 || s.Length > max)
                throw new ArgumentException("Введите текст длиной от 1 до " + max + " символов.");
            return s;
        }

        public static string Phone(string input)
        {
            string s = Regex.Replace(input ?? "", @"[\s()\-]", "");
            if (!Regex.IsMatch(s, @"^\+[1-9][0-9]{6,14}$"))
                throw new ArgumentException("Введите номер в международном формате, например +70000000001.");
            return s;
        }

        public static long Cents(string input)
        {
            decimal amount;
            if (!decimal.TryParse((input ?? "").Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount)
                || amount < 0 || amount > 1000000000m || decimal.Round(amount, 2) != amount)
                throw new ArgumentException("Проверьте сумму в рублях. Допустимо до двух знаков после запятой.");
            return checked((long)(amount * 100m));
        }

        public static int Number(string text, int min)
        {
            int n;
            if (!int.TryParse(text, out n) || n < min)
                throw new ArgumentException("Введите целое число от " + min + ".");
            return n;
        }

        public static DateTime Moscow(DateTime utc)
        {
            return DateTime.SpecifyKind(utc.AddHours(3), DateTimeKind.Unspecified);
        }

        public static DateTime Utc(DateTime local)
        {
            return DateTime.SpecifyKind(local.AddHours(-3), DateTimeKind.Utc);
        }

        public static DateTime Today { get { return Moscow(DateTime.UtcNow).Date; } }
    }
}
