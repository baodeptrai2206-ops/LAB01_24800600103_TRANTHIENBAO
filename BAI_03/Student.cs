using System;

namespace BAI_03
{
    internal class Student : Person
    {
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public Student() { }

        public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
            : base(maSo, hoTen, khoa)
        {
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public override string ToString()
        {
            return $"{MaSo} - {HoTen} - {Khoa} - DiemTB: {DiemTB:0.0} - SDT: {SoDienThoai ?? "Khong co"}";
        }
    }
}