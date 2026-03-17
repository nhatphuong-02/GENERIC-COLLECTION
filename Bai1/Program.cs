Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<int> list = new List<int>();
list.Add(0);
list.Add(4);
list.Add(6);

Console.Write("Danh sach so nguyen: ");
list.ForEach(x=>Console.Write(x+ " "));