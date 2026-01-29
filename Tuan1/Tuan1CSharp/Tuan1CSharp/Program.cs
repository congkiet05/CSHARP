using System;

class Program
{
    static string hoTenSV = "Đặng Công Kiệt";
    static string msv = "23115053122115";

    static void Main(string[] args)
    {
        // Thiết lập Unicode để nhập/xuất tiếng Việt không bị lỗi font
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== MENU BÀI TẬP MẢNG & CHUỖI ===");
            Console.WriteLine("4. Tính tổng mảng số nguyên");
            Console.WriteLine("5. Tìm giá trị lớn nhất trong mảng");
            Console.WriteLine("6. Đếm số phần tử chẵn");
            Console.WriteLine("7. Tách họ tên thành mảng");
            Console.WriteLine("8. Tìm từ dài nhất trong chuỗi");
            Console.WriteLine("9. Đếm số chuỗi khác null/rỗng");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn bài tập (0-9): ");

            string choice = Console.ReadLine();
            Console.WriteLine("--------------------------");

            switch (choice)
            {
                case "4": Bai4_TongMang(); break;
                case "5": Bai5_TimMax(); break;
                case "6": Bai6_DemChan(); break;
                case "7": Bai7_TachHoTen(); break;
                case "8": Bai8_TuDaiNhat(); break;
                case "9": Bai9_DemChuoiKhacNull(); break;
                case "0": return;
                default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
            }

            Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
        }
    }

    static int[] NhapMangSoNguyen()
    {
        Console.Write("Nhập số phần tử n: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return null;

        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhập phần tử thứ {i}: ");
            arr[i] = int.Parse(Console.ReadLine());
        }
        return arr;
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

    static void InThongTin()
    {
        Console.WriteLine($"[SV: {hoTenSV} - MSV: {msv}]");
    }

    static void Bai4_TongMang()
    {
        InThongTin();
        int[] arr = NhapMangSoNguyen();
        if (arr == null) { Console.WriteLine("Lỗi: Mảng chưa được khởi tạo!"); return; }

        int tong = 0;
        foreach (int x in arr) tong += x;
        Console.WriteLine($"Tổng các phần tử: {tong}");
    }

    static void Bai5_TimMax()
    {
        InThongTin();
        int[] arr = NhapMangSoNguyen();
        if (arr == null || arr.Length == 0) return;

        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max) max = arr[i];
        }
        Console.WriteLine($"Giá trị lớn nhất: {max}");
    }

    static void Bai6_DemChan()
    {
        InThongTin();
        int[] arr = NhapMangSoNguyen();
        if (arr == null) { Console.WriteLine("Số phần tử chẵn: 0"); return; }

        int count = 0;
        foreach (int x in arr) if (x % 2 == 0) count++;
        Console.WriteLine($"Số phần tử chẵn: {count}");
    }

    static void Bai7_TachHoTen()
    {
        InThongTin();
        Console.Write("Nhập họ tên: ");
        string input = Console.ReadLine();

        if (input == null) return;

        string[] words = input.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (words == null) return;

        Console.WriteLine("Kết quả tách mảng:");
        foreach (string w in words) Console.WriteLine(w);
    }

    static void Bai8_TuDaiNhat()
    {
        InThongTin();
        Console.Write("Nhập một câu: ");
        string input = Console.ReadLine();

        if (input == null) return;

        string[] words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return;

        string longest = words[0];
        foreach (string w in words)
            if (w.Length > longest.Length) longest = w;

        Console.WriteLine($"Từ dài nhất: {longest}");
    }

    static void Bai9_DemChuoiKhacNull()
    {
        InThongTin();
        Console.Write("Nhập số lượng chuỗi trong mảng: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

        string[] arr = new string[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhập chuỗi thứ {i} (Để trống nếu muốn giả lập rỗng): ");
            arr[i] = Console.ReadLine();
        }

        int count = 0;
        foreach (string s in arr)
        {
            // Kiểm tra khác null và khác rỗng/khoảng trắng
            if (!string.IsNullOrWhiteSpace(s)) count++;
        }
        Console.WriteLine($"Số phần tử khác null và rỗng: {count}");
    }
}