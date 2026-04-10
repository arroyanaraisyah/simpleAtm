Rekening rekening = new Rekening("110904");

bool ulang = true;
int jumlah;
string pilihan;

while(ulang)
{
    Console.WriteLine("Menu ATM");
    Console.WriteLine("1. Display Info \n 2. Setor Uang \n 3. Tarik Uang \n 4. Keluar");
    Console.WriteLine("Input Pilihan: ");
    pilihan = Console.ReadLine();

    switch (pilihan)
    {
        case "1":
            rekening.DisplayInfo();
            break;
        case "2":
            Console.WriteLine("Maukkan Jumlah Uang: Rp ");
            jumlah = int.Parse(Console.ReadLine());
            rekening.SetorUang(jumlah);
            break;
        case "3":
            Console.WriteLine("Maukkan Jumlah Uang: Rp ");
            jumlah = int.Parse(Console.ReadLine());
            rekening.TarikUang(jumlah);
            break;
        case "4":
            Console.WriteLine("Terimaksih Sudah Menggunakan Layanan Kami!");
            ulang = false;
            break;
    }
}

class Rekening
{
    private string _noRekening;
    private int _saldo;

    //public string NoRekening
    //{
    //    set
    //    {
    //        _noRekening = value;
    //    }
    //}

    public int Saldo
    {
        get { return _saldo; }
        set
        {
            if (value < 0) Console.WriteLine("Saldo tidak boleh Negatif!");
            else _saldo = value;
        }
    }

    public string NoRekening
    {
        get { return _noRekening; }
    }

    public Rekening (string no_rekening)
    {
        _noRekening = no_rekening;
        _saldo = 100000;
    }


    public void DisplayInfo()
    {
        Console.WriteLine("Menampilkan Info...");
        Console.WriteLine($"No. Rekening: {NoRekening}");
        Console.WriteLine($"Saldo saat ini: Rp {Saldo}");
    }

    public void SetorUang(int jumlah)
    {
        if (jumlah < 0)
        {
            Console.WriteLine("Jumlah Uang Tidak Boleh Negatif!");
        }
        else
        {
            Saldo += jumlah;
            Console.WriteLine("Berhasil Setor Uang!");
            Console.WriteLine($"Saldo Saat Ini: Rp {Saldo}");
        }
    }

    public void TarikUang(int jumlah)
    {
        if(jumlah > Saldo)
        {
            Console.WriteLine("Saldo Tidak Mencukupi");
        }
        else
        {
            Saldo -= jumlah;
            Console.WriteLine("Berhasil Tarik Uang");
            Console.WriteLine($"Saldo Saat Ini: Rp {Saldo}");
        }
    }
}
