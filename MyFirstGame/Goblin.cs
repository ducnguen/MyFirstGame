namespace MyFirstGame;

public class Goblin : NhanVat
{
    public Goblin(String Ten, int Mau, int SatThuong) : base( Ten, Mau, SatThuong)
    {
        
    }

    public override void TanCong(NhanVat mucTieu)
    {
        int satThuongThucTe = random.Next((int)(this.SatThuong*0.8), (int)(this.SatThuong*1.21));
        mucTieu.NhanSatThuong(satThuongThucTe);
        if (random.Next(1, 101) <= 25)
        {
            base.TanCong(mucTieu);
            Console.WriteLine($"Ban bi {this.Ten} danh tra 2 lan");
        }
        Console.WriteLine($"{this.Ten} danh {mucTieu.Ten} gay {satThuongThucTe}");
    }
    
}