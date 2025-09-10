namespace MyFirstGame;

public class Dragon : NhanVat
{
    public Dragon(String Ten, int Mau, int SatThuong) : base(Ten, Mau, SatThuong)
    {
        
    }
    public override void TanCong(NhanVat mucTieu)
    {
        int satThuongThucTe = random.Next((int)(this.SatThuong*0.8), (int)(this.SatThuong*1.2));
        int tongSatThuong = satThuongThucTe;
        if (random.Next(1, 101) <= 50)
        {
            int khacLua = 10;
            tongSatThuong += khacLua;
            Console.WriteLine($"Ban da dinh ki nang dac biet gay them {khacLua} sat thuong");
        }
        Console.WriteLine($"Rong gay {tongSatThuong} cho ban");
        mucTieu.NhanSatThuong(tongSatThuong);
    }
}