using System;

class Program
{
    static void Main(string[] args)
    {
        // Thiết lập Unicode để nhập/xuất tiếng Việt không bị lỗi font
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== MENU BÀI TẬP CHUỖI ===");
            Console.WriteLine("1. Chuẩn hoá họ tên");
            Console.WriteLine("2. Đếm số từ trong chuỗi");
            Console.WriteLine("3. Kiểm tra chuỗi đối xứng");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn bài tập (0-3): ");

            string choice = Console.ReadLine();
            Console.WriteLine("--------------------------");

            switch (choice)
            {
                case "1":
                    Bai1_ChuanHoaHoTen();
                    break;
                case "2":
                    Bai2_DemSoTu();
                    break;
                case "3":
                    Bai3_KiemTraDoiXung();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }

            Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
            Console.ReadKey();
        }
    }

    static void Bai1_ChuanHoaHoTen()
    {
        Console.Write("Nhập vào họ tên: ");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Lỗi: Chuỗi null hoặc chỉ chứa khoảng trắng!");
            return;
        }

        // Tách từ và loại bỏ khoảng trắng dư thừa
        string[] words = input.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < words.Length; i++)
        {
            // Đưa về chữ thường trước khi viết hoa chữ đầu
            string word = words[i].ToLower();
            words[i] = char.ToUpper(word[0]) + word.Substring(1);
        }

        string result = string.Join(" ", words);
        Console.WriteLine($"Kết quả: \"{result}\"");
    }

    static void Bai2_DemSoTu()
    {
        Console.Write("Nhập vào một chuỗi: ");
        string input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Số từ: 0");
        }
        else
        {
            string[] words = input.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine($"Số từ đếm được: {words.Length}");
        }
    }
    static void Bai3_KiemTraDoiXung()
    {
        Console.Write("Nhập vào chuỗi: ");
        string input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Kết quả: Không đối xứng (Chuỗi null)");
            return;
        }

        // Loại bỏ khoảng trắng và đưa về chữ thường để so sánh chính xác
        string cleanString = input.Replace(" ", "").ToLower();

        if (cleanString.Length == 0)
        {
            Console.WriteLine("Kết quả: Không đối xứng (Chuỗi rỗng)");
            return;
        }

        bool isSymmetric = true;
        int length = cleanString.Length;

        // Thuật toán: So sánh cặp ký tự đầu - cuối lùi dần vào giữa
        for (int i = 0; i < length / 2; i++)
        {
            if (cleanString[i] != cleanString[length - 1 - i])
            {
                isSymmetric = false;
                break;
            }
        }

        if (isSymmetric)
            Console.WriteLine("Kết quả: Đây là chuỗi đối xứng.");
        else
            Console.WriteLine("Kết quả: Chuỗi KHÔNG đối xứng.");
    }
}