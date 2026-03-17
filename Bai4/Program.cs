Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<int> list = new List<int> { 2, 3, 6, 7, 9, 10, 8 };
var soChan = list.Where(x => x % 2 == 0).Count();
Console.WriteLine($"Co {soChan} so chan trong danh sach");