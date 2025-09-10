using MyFirstGame;

NhanVat anhHung = new NhanVat("Duc", 1000, 50);

List<NhanVat> quaiVat = new List<NhanVat>();
quaiVat.Add(new MaSoi("MaSoi", 100, 10));
quaiVat.Add(new Dragon("Dragon", 100, 15));
quaiVat.Add(new Rabit("Rabit", 100, 10));
while (anhHung.ConSong && quaiVat.Count > 0)
{
    Console.WriteLine("So quai vat");
    for (int i = 0; i < quaiVat.Count; i++)
    {
        Console.WriteLine($"{i+1}. {quaiVat[i].Ten} {quaiVat[i].Mau}");
    }
    Console.WriteLine($"Mau anh hung con {anhHung.Mau}");
    if (anhHung.SoBinhMau <= 0)
    {
        Console.WriteLine("Ban da het binh mau");
    }
    else
    {
        Console.WriteLine($"So binh mau ban co {anhHung.SoBinhMau}");
    }
    Console.WriteLine($"Lượt của: {anhHung} vs {quaiVat}"); 
    Console.WriteLine("Ban chon 1: Tan cong, bo:Bo chay, h: hoi mau");
    
    String luaChon= Console.ReadLine();
    bool nguoiChoiHanhDong = false;
    int soLuaChon;
    if (luaChon.ToLower() == "bo")
    {
        Console.WriteLine("Ban da bo cuoc");
        break;
    }
    else if (luaChon.ToLower() == "hh")
    {
        if (anhHung.SoBinhMau > 0)
        {
            anhHung.HoiMau(30);
            nguoiChoiHanhDong = true;
        }
    }
    else if (int.TryParse(luaChon, out soLuaChon))
    {
        int mucTieuIndex = soLuaChon - 1;
        
        
         if (mucTieuIndex >=0 && mucTieuIndex < quaiVat.Count)
        {
            NhanVat mucTieu = quaiVat[mucTieuIndex];
            anhHung.TanCong(mucTieu);
            if (!mucTieu.ConSong)
            {
                quaiVat.Remove(mucTieu);
            }

            nguoiChoiHanhDong = true;
        }
         
    }
    else
    {
        Console.WriteLine("Ban nhap sai gia tri");
    }

    if (nguoiChoiHanhDong == true && quaiVat.Count > 0 && anhHung.ConSong)
    {
        foreach (var quai in quaiVat)
        {
            quai.TanCong(anhHung);
        }
    }
}
if (!anhHung.ConSong)
{
    Console.WriteLine($"{anhHung.Ten} da thua cuoc");
}
else
{
    Console.WriteLine($"{anhHung.Ten} da chien thang");
}

