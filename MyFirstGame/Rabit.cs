namespace MyFirstGame;

public class Rabit : NhanVat
{
    public Rabit(String Ten, int Mau, int SatThuong) : base(Ten, Mau, SatThuong)
    {
        
    }

    public override void TanCong(NhanVat mucTieu)
    {
        int satThuongThucTe = random.Next((int)(this.SatThuong*0.6), (int)(this.SatThuong*0.7));
        mucTieu.NhanSatThuong(satThuongThucTe);
        Console.WriteLine($"Con {this.Ten} gay cho ban {satThuongThucTe} sat thuong");
    }

    public override void NhanSatThuong(int LuongSatThuong)
    {
        if (random.Next(1,101) <= 20)
        {
            Console.WriteLine($"{Ten} da ne duoc chieu");
        }
        else
        {
            this.Mau -= LuongSatThuong;
        }
        
    }
}                 