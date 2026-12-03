Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Bai tap lam quen ===");

int a = NhapSoNguyen("Nhap so nguyen a: ");
int b = NhapSoNguyen("Nhap so nguyen b: ");
int c = NhapSoNguyen("Nhap so nguyen c: ");

int tong = a + b + c;
long tich = (long)a * b * c;
double trungBinhCong = (double)tong / 3;
int max = Math.Max(a, Math.Max(b, c));
int min = Math.Min(a, Math.Min(b, c));

Console.WriteLine("Tong 3 so: {0}", tong);
Console.WriteLine("Tich 3 so: {0}", tich);
Console.WriteLine("Trung binh cong 3 so: {0:F2}", trungBinhCong);
Console.WriteLine("Gia tri lon nhat: {0}", max);
Console.WriteLine("Gia tri nho nhat: {0}", min);
Console.WriteLine("Nhan phim bat ky de thoat...");
Console.ReadKey();

static int NhapSoNguyen(string thongBao)
{
    int so;
    while (true)
    {
        Console.Write(thongBao);
        string input = Console.ReadLine();
        if (input != null && int.TryParse(input, out so))
        {
            return so;
        }
        Console.WriteLine("=> Vui long nhap mot so nguyen hop le.");
    }
}
