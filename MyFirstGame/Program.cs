// See https://aka.ms/new-console-template for more information

NhanVat nguoiChoi = new NhanVat();
nguoiChoi.mau = 100;
nguoiChoi.ten = "Duc";

NhanVat quaiVat = new NhanVat();
quaiVat.mau = 100;
quaiVat.ten = "Dragon";

while (nguoiChoi.mau > 0 && quaiVat.mau > 0)
{
    Console.WriteLine($"Chao mung {nguoiChoi}");
    Console.WriteLine($"Ban co {nguoiChoi.mau}");
    Console.WriteLine($"Mau quai {quaiVat.mau}");
    Console.WriteLine($"Ban lua chon 1: Tan Cong 2: Bo chay");
    String luaChon = Console.ReadLine();
    
    if (luaChon == "1")
    {
        
            int satThuongNguoiChoi = 30;
            quaiVat.mau -= satThuongNguoiChoi;
            Console.WriteLine($"Ban vua gay {satThuongNguoiChoi} Quai con {quaiVat.mau}");
            
            if (quaiVat.mau > 0)
            {
                int satThuongQuai = 20;
                nguoiChoi.mau -= satThuongQuai;
                Console.WriteLine($"Ban bi quai danh tra {satThuongQuai} Ban con {nguoiChoi.mau}");
            }
    }
    else if (luaChon == "2")
    {
        Console.WriteLine("Ban da chay tron thanh cong");
        break;
    }
    else
    {
        Console.WriteLine("Ban nhap khong  hop le");
    }
    
    Console.WriteLine("Tran dau ket thuc");
    if (quaiVat.mau <= 0 && nguoiChoi.mau > 0)
    {
        Console.WriteLine("Ban da chien thang");
    }
    else if(quaiVat.mau >= 0 && nguoiChoi.mau <= 0)
    {
        Console.WriteLine("Ban da thua cuoc");
    }
    
        
}
public class NhanVat
{
    public int mau;
    public String ten;
};