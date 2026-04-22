

Console.WriteLine();
System.Console.WriteLine("pilih metode: ");
System.Console.WriteLine("1. Bank Tramsfer\n 2. E-wallet\n 3. Kartu kredit");
string pilihan = Console.ReadLine();

switch (pilihan)
{
    case "1":
    BankTransfer bankTransfer = new BankTransfer();
    bankTransfer.Bayar(100000);
    break;
}

switch (pilihan)
{
    case "2":
    Ewallet ewallet = new Ewallet();
   ewallet.Bayar(100000);
    break;
}

switch (pilihan)
{
    case "3":
    KartuKredit kartuKredit = new KartuKredit();
    kartuKredit.Bayar(100000);
    break;
}

class MetodePembayaran
{
    public virtual void Bayar(int jumlah)
    {
        System.Console.WriteLine(($"Segera lakukan pembayaran sebesar Rp{jumlah}"));
    }
}

class BankTransfer : MetodePembayaran
{
    public override void Bayar (int jumlah)
    {
       System.Console.WriteLine($"Silahkan Tramsfer sejumlah Rp {jumlah} ke nomor rekening 123456");
    }
}

class Ewallet : MetodePembayaran 
{
    public override void Bayar (int jumlah)
    {
       System.Console.WriteLine($"Saldo terpotong sejumlah Rp {jumlah} ");
    }
}

class KartuKredit  : MetodePembayaran 
{
    public override void Bayar (int jumlah)
    {
       System.Console.WriteLine($"Transaksi sejumlah Rp {jumlah} Berhasil dilakukan");
    }
}

