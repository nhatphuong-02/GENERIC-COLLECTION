Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<string> list = new List<string> { "Hoang", "Thinh", "Tu", "Nhat", "Phuong", "Nguyen"};


Console.Write("Danh sach truoc khi xoa: ");
list.ForEach(x => Console.Write(x + " "));

Console.Write("\n\nNhap ten muon xoa (Ghi hoa ten): ");
var ten = Console.ReadLine();


if (list.Any(x => x.Equals(ten)))
{
    list.RemoveAll(x => x.Equals(ten));
    Console.WriteLine("Xoa ten thanh cong!");
}
else
    Console.WriteLine("Ten khong ton tai!");

Console.Write("\nDanh sach sau khi xoa: ");
list.ForEach(x => Console.Write(x + " "));