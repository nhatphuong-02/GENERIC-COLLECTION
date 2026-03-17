Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<int> list = new List<int> { 3, 8, 15, 9, 6, 7, 10 };
list.Sort();

Console.Write("Danh sach sau khi sap xep: ");
list.ForEach(x => Console.Write(x + " "));

