Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

List<int> list = new List<int> {9, 1, 2, 5, 6, 6, 5, 3, 10, 3, 6, 7, 9, 10 };
Console.Write("Danh sach: ");
list.ForEach(x => Console.Write(x + " "));

Console.Write("\nDanh sach sau khi loai bo phan tu trung lap: ");
var newList = list.Distinct().ToList();
newList.ForEach(x => Console.Write(x + " "));