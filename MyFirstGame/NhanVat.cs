namespace MyFirstGame;

public class NhanVat
{
    public String Ten { get; protected set; }

    protected int MauToiDa;

    public int SoBinhMau { get; protected set; }
    public int Mau{get; protected set;}
    public int SatThuong{get; protected set;}
    
    protected Random random = new Random();
    public NhanVat(String Ten, int Mau, int SatThuong)
    {
        this.Ten = Ten;
        this.Mau = Mau;
        this.MauToiDa = Mau;
        this.SatThuong = SatThuong;
        this.SoBinhMau = 3;
    }

    public void HoiMau(int congMau)
    {
        if (SoBinhMau > 0)
        {
            SoBinhMau --;
            Mau += congMau;
            if (Mau > MauToiDa)
            {
                Mau = MauToiDa;
            }
            Console.WriteLine($"Ban vua hoi {congMau}");
        }
        
    }
    public virtual void TanCong(NhanVat mucTieu)
    {
        int satThuongThucTe = random.Next((int)(this.SatThuong*0.8), (int)(this.SatThuong*1.21));
        Console.WriteLine($"{this.Ten} danh {mucTieu.Ten} gay {satThuongThucTe}");
        mucTieu.NhanSatThuong(satThuongThucTe);
    }

    public virtual void NhanSatThuong(int LuongSatThuong)
    {
        this.Mau -=  LuongSatThuong;
    }

    public override string ToString()
    {
        return this.Ten;
    }

    public bool ConSong => this.Mau > 0;
}