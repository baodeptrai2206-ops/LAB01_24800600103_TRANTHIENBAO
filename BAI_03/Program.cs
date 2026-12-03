using System;
using System.Collections.Generic;
using System.Linq;
using BAI_03;

Console.OutputEncoding = System.Text.Encoding.UTF8;
List<Person> danhSach = new List<Person>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
    Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
    Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");
    string? luaChon = Console.ReadLine();

    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSachSV(danhSach.OfType<Student>()); break;
        case "4": XuatDanhSachGV(danhSach.OfType<Teacher>()); break;
        case "5": ThongKeSoLuong(); break;
        case "6": XuatSVKhoaCNTT(); break;
        case "7": XuatGVChuyenMonLapTrinh(); break;
        case "8": XuatSVMaxDiemCNTT(); break;
        case "9": ThongKeXepLoai(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey();
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");
    string maSo = NhapMaSoKhongTrung("Ma so: ", danhSach.OfType<Student>());

    Console.Write("Ho ten: ");
    string hoTen = Console.ReadLine() ?? "";

    Console.Write("Khoa: ");
    string khoa = Console.ReadLine() ?? "";

    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

    Console.Write("So dien thoai (co the bo trong): ");
    string? sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput;

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them sinh vien thanh cong!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIANG VIEN ---");
    string maSo = NhapMaSoKhongTrung("Ma so: ", danhSach.OfType<Teacher>());

    Console.Write("Ho ten: ");
    string hoTen = Console.ReadLine() ?? "";

    Console.Write("Khoa: ");
    string khoa = Console.ReadLine() ?? "";

    Console.Write("Chuyen mon: ");
    string chuyenMon = Console.ReadLine() ?? "";

    danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("=> Them giang vien thanh cong!");
}

void XuatDanhSachSV(IEnumerable<Student> ds)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in ds)
        Console.WriteLine(sv);
}

void XuatDanhSachGV(IEnumerable<Teacher> ds)
{
    Console.WriteLine("\n--- DANH SACH GIANG VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var gv in ds)
        Console.WriteLine(gv);
}

void ThongKeSoLuong()
{
    Console.WriteLine("\n--- SO LUONG TUNG DANH SACH ---");
    int soSV = danhSach.OfType<Student>().Count();
    int soGV = danhSach.OfType<Teacher>().Count();
    Console.WriteLine("Tong so sinh vien: " + soSV);
    Console.WriteLine("Tong so giang vien: " + soGV);
}

void XuatSVKhoaCNTT()
{
    var ketQua = danhSach.OfType<Student>()
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachSV(ketQua);
}

void XuatGVChuyenMonLapTrinh()
{
    var ketQua = danhSach.OfType<Teacher>()
        .Where(x => x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase)
                 || x.ChuyenMon.Contains("Lập trình", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachGV(ketQua);
}

void XuatSVMaxDiemCNTT()
{
    Console.WriteLine("\n--- SINH VIEN DIEM CAO NHAT KHOA CNTT ---");
    var dsCNTT = danhSach.OfType<Student>()
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));

    if (!dsCNTT.Any())
    {
        Console.WriteLine("(Khong co sinh vien thuoc khoa CNTT)");
        return;
    }

    var svMax = dsCNTT.OrderByDescending(x => x.DiemTB).First();
    Console.WriteLine(svMax);
}

void ThongKeXepLoai()
{
    Console.WriteLine("\n--- THONG KE XEP LOAI HOC LUC ---");
    var dsSV = danhSach.OfType<Student>();
    if (!dsSV.Any())
    {
        Console.WriteLine("(Khong co du lieu sinh vien)");
        return;
    }

    var thongKe = dsSV
        .GroupBy(x => XepLoai(x.DiemTB))
        .Select(g => new
        {
            Loai = g.Key,
            SoLuong = g.Count()
        });

    foreach (var nhom in thongKe)
    {
        Console.WriteLine("Xep loai: {0,-12} | So luong: {1}", nhom.Loai, nhom.SoLuong);
    }
}

string XepLoai(double diemTB)
{
    if (diemTB >= 9.0) return "Xuat sac";
    if (diemTB >= 8.0) return "Gioi";
    if (diemTB >= 6.5) return "Kha";
    if (diemTB >= 5.0) return "Trung binh";
    return "Yeu";
}

string NhapMaSoKhongTrung(string thongBao, IEnumerable<Person> dsHienTai)
{
    while (true)
    {
        Console.Write(thongBao);
        string maSo = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(maSo))
        {
            Console.WriteLine("=> Ma so khong duoc de trong!");
            continue;
        }
        if (dsHienTai.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("=> Ma so da ton tai, vui long nhap ma khac!");
            continue;
        }
        return maSo;
    }
}

double NhapSoThuc(string thongBao, double min, double max)
{
    double gtri;
    while (true)
    {
        Console.Write(thongBao);
        if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min && gtri <= max)
            return gtri;
        Console.WriteLine("=> Gia tri khong hop le, nhap lai (tu " + min + " den " + max + ").");
    }
}