Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<int> list = new List<int> { 3, 6, 7, 9, 10, 6, 5, 4, 3, 4, 5, 7, 7, 6, 3, 3 };
var bai17 = list.GroupBy(x => x).OrderByDescending(x => x.Count()).First();
Console.WriteLine("So xuat hien nhieu nhat la: " + bai17.Key);