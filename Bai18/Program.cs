using Bai18;

Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");
List<SinhVien> list = new List<SinhVien>
{
    new SinhVien { Name = "An", Score = 8.5 },
    new SinhVien { Name = "Binh", Score = 7.0 },
    new SinhVien { Name = "An", Score = 9.0 },
    new SinhVien { Name = "Cuong", Score = 6.5 }
};
var bai18 = list.OrderByDescending(x => x.Score).First();
Console.WriteLine($"Sinh vien co diem cao nhat la: Ten: {bai18.Name}; Diem: {bai18.Score}");