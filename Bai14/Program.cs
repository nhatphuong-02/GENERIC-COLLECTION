using SinhVien;

Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<Sinhvien> list = new List<Sinhvien>()
{
    new Sinhvien { Id = 1, Name = "Thinh" },
    new Sinhvien{Id = 2, Name = "Phuong"},
    new Sinhvien{Id = 3, Name = "Nhat"},
    new Sinhvien{Id =4, Name = "Hoang"}
};

Console.WriteLine("Danh sach truoc khi xoa: ");
list.ForEach(x => Console.WriteLine($"Id: {x.Id}, Ten: {x.Name}"));

Console.Write("\n\nNhap id muon xoa: ");
int id = int.Parse(Console.ReadLine());


if (list.Any(x => x.Id == id))
{
    list.RemoveAll(x => x.Id == id);
    Console.WriteLine("Xoa sinh vien thanh cong!");
}
else
    Console.WriteLine("Id khong ton tai!");

Console.WriteLine("\nDanh sach sau khi xoa: ");
list.ForEach(x => Console.WriteLine($"Id: {x.Id}, Ten: {x.Name}"));