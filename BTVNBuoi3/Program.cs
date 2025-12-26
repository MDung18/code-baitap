// See https://aka.ms/new-console-template for more information


class Program
{
    const double VAT = 0.1;
    // 1. Khai báo hằng số
    const int MIN_PER_HOUR = 60;
    const int SALARY_PER_HOUR = 45000;
    
    static void Main()
    {
        Console.WriteLine("Chon bai tap đe chay:");
        Console.WriteLine("1. Bai tap VAT (Bai 1)");
        Console.WriteLine("2. Bai tap tien đien (Bai 2)");
        Console.WriteLine("3. Bai tap gio lam viec (Bai 3)");
        Console.WriteLine("4. Bai tap lam tron gia hang (Bai 4)");
        Console.Write("Nhap lua chon (1 hoac 2 hoac 3 hoac 4): ");

        int chon = int.Parse(Console.ReadLine());

        switch (chon)
        {
            case 1:
                BaiTap1();
                break;
            case 2:
                BaiTap2();
                break;
            case 3:
                BaiTap3();
                break;
            case 4:
                BaiTap4();
                break;
            default:
                Console.WriteLine("Lua chon khong hop le!");
                break;
        }

        Console.WriteLine("Nhan phim bat ky đe ket thuc...");
        Console.ReadKey();
    }

    // ===== BÀI TẬP 1 =====
    static void BaiTap1()
    {
        
        

        double donGia;
        int soLuong;

        NhapDuLieu(out donGia, out soLuong);
        TangSoLuong(ref soLuong);
        double tongTien, thueVAT;
        TinhTien(donGia, soLuong, out tongTien, out thueVAT);
        int tongTienInt = (int)tongTien;

        Console.WriteLine("Đon gia: " + donGia);
        Console.WriteLine("So luong sau khi tang: " + soLuong);
        Console.WriteLine("Thue VAT: " + thueVAT);
        Console.WriteLine("Tong tien (double): " + tongTien);
        Console.WriteLine("Tổng tien (int): " + tongTienInt);
    }

    static void NhapDuLieu(out double donGia, out int soLuong)
    {
        Console.Write("Nhap đon gia: ");
        donGia = double.Parse(Console.ReadLine());
        Console.Write("Nhap so luong: ");
        soLuong = int.Parse(Console.ReadLine());
    }

    static void TangSoLuong(ref int soLuong)
    {
        soLuong++;
    }

    static void TinhTien(double donGia, int soLuong, out double tongTien, out double thueVAT)
    {
        double thanhTien = donGia * soLuong;
        thueVAT = thanhTien * VAT;
        tongTien = thanhTien + thueVAT;
    }

    // ===== BÀI TẬP 2 =====
    static void BaiTap2()
    {
        const int WH_TO_KWH = 1000;
        const int PRICE_PER_KWH = 2500;

        int dienWh = 3560; // Ví dụ

        double tienDien = TinhTienDien(ref dienWh, WH_TO_KWH, PRICE_PER_KWH);

        Console.WriteLine("Đien tieu thu (kWh): " + dienWh);
        Console.WriteLine("Tien đien phai tra: " + tienDien);
    }

    static double TinhTienDien(ref int dien, int whToKwh, int pricePerKwh)
    {
        double kWh = (double)dien / whToKwh;
        int kWhLamTron = (int)Math.Round(kWh);
        dien = kWhLamTron;
        return kWhLamTron * pricePerKwh;
    }
    static void BaiTap3()
    {
        // 2. Nhập tổng số phút làm việc
        int tongSoPhut;
        Console.Write("Nhap tong so phut lam viec: ");
        tongSoPhut = int.Parse(Console.ReadLine());

        // 3. Gọi hàm tính lương
        double tienLuong = TinhLuong(ref tongSoPhut);

        // 4. In kết quả
        Console.WriteLine("So gio lam viec (đa lam tron): " + tongSoPhut);
        Console.WriteLine("Tien luong phai tra: " + tienLuong);

        Console.ReadKey();
    }
    static double TinhLuong(ref int soPhut)
    {
        // Quy đổi phút sang giờ (ép kiểu)
        double soGio = (double)soPhut / MIN_PER_HOUR;

        // Làm tròn số giờ
        int soGioLamTron = (int)Math.Round(soGio);

        // Ghi đè lại biến ban đầu bằng ref
        soPhut = soGioLamTron;

        // Tính tiền lương
        double tienLuong = soGioLamTron * SALARY_PER_HOUR;

        return tienLuong;
    }
    static void BaiTap4()
    {
        // 3. Hàm xử lý giá
        double TinhGiaSauThue(ref double giaGoc)
        {
            double tienVAT = giaGoc * VAT;
            double giaSauThue = giaGoc + tienVAT;

            // Ghi đè giá gốc bằng giá sau thuế làm tròn xuống kiểu int
            giaGoc = (int)Math.Floor(giaSauThue);

            // Trả về giá sau thuế chưa làm tròn
            return giaSauThue;
        }

        // 2. Dữ liệu đầu vào
        double giaGoc = 125000.75;

        // Gọi hàm xử lý
        double giaSauThueDouble = TinhGiaSauThue(ref giaGoc);

        // 4. Hiển thị kết quả
        Console.WriteLine("Gia sau thue (double, chua lam tron): " + giaSauThueDouble);
        Console.WriteLine("Gia sau thue đa lam tron (int): " + giaGoc);
    }
}