namespace MyFirstGame;

public class MaSoi : NhanVat
{
    public MaSoi(String Ten, int Mau, int SatThuong) : base(Ten, Mau, SatThuong)
    {
    
    }
    
    public override void TanCong(NhanVat mucTieu)
    {
        int satThuongThucTe = random.Next((int)(this.SatThuong*0.8) , (int)(this.SatThuong * 1.2));
        mucTieu.NhanSatThuong(satThuongThucTe);
        Console.WriteLine($"Ban bi cao {satThuongThucTe} tu {this.Ten}");
        int hoiMau = (int)(satThuongThucTe * 0.5);
        this.Mau += hoiMau;
        Console.WriteLine($"Soi tu hoi {hoiMau} tu ki nang");
        if (this.Mau > this.MauToiDa)
        {
            this.Mau = this.MauToiDa;
        }
    }
    
}