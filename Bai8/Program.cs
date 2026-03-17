Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<int> list = new List<int> {12, 8, 16, 3, 6, 7, 9, 10 };
Console.Write("Danh sach truoc khi dao nguoc: ");
list.ForEach(x => Console.Write(x + " "));

Console.Write("\nDanh sach sau khi dao nguoc: ");
list.Reverse();
list.ForEach(x => Console.Write(x + " "));