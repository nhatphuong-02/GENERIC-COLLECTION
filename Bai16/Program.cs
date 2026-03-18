Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n");

Console.Write("Nhap chuoi: ");
var input = Console.ReadLine().ToLower().Trim();

Dictionary<char, int> count = new Dictionary<char, int>();
foreach(char c in input)
    count[c] = count.ContainsKey(c) ? count[c] + 1 : 1 ;

Console.WriteLine("Ket qua: ");
foreach(var item in count)
    Console.WriteLine(item.Key+": "+item.Value);