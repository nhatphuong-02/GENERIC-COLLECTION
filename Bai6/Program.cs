Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<String> list  = new List<String>{"apple", "grape", "mango", "peach", "lemon" };
Console.Write("Danh sach gom: ");
list.ForEach(x => Console.Write(x+" "));

var chuoi1 = "lemon";
var chuoi2 = "orange";
Console.WriteLine(list.Any(x => x.Equals(chuoi1)) ? $"\n\nChuoi {chuoi1} co ton tai trong danh sach" : $"\n\nChuoi {chuoi1} khong ton tai trong danh sach");
Console.WriteLine(list.Any(x => x.Equals(chuoi2)) ? $"\n\nChuoi {chuoi2} co ton tai trong danh sach" : $"\n\nChuoi {chuoi2} khong ton tai trong danh sach");
