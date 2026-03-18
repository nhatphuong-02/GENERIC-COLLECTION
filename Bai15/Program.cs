Console.WriteLine("Quach Nhat Phuong\nMa sinh vien: 2415053122336\nLop hoc phan: 225LTC#01\n"); 

Dictionary<string, string> tuDien = new Dictionary<string, string>
{
    ["blue"] = "mau xanh bien",
    ["red"] = "mau do",
    ["green"] = "mau xanh la"
};

Console.Write("Nhap tu tieng Anh: ");
var word = Console.ReadLine();
bool a = false;

foreach (var item in tuDien)
{
    if (item.Key.Equals(word))
    {
        Console.Write(word+": "+item.Value);
        a = true;
        break;
    }
}

if (!a)
    Console.WriteLine("Khong tim thay nghia cua: " + word);