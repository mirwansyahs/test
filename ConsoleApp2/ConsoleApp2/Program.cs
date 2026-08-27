// See https://aka.ms/new-console-template for more information
Barang Barang = new Barang();

public class Barang
{

    public String inputIdBarang;
    public String inputQtyBarang;
    public int totalBayar;
    public String inputLanjutan = "Y";
    public String inputLanjutanApps = "Y";

    public List<listItemBarang> listItem = new List<listItemBarang>();
    public List<listCart> listCarts = new List<listCart>();
    public Barang()
    {
        setListBarang();
        getList();
        while (inputLanjutan.ToLower() == "y")
        {
            kasir();
        }
        Console.WriteLine("Jumlah barang = " + listCarts.Count);
        Console.WriteLine("List Barang yang dibeli");
        var no = 1;
        foreach (listCart cart in listCarts)
        {
            Console.WriteLine(no + ". [" + listItem[cart.idBarang].idBarang + "] " + listItem[cart.idBarang].namaBarang + " - " + cart.qty + "pcs | Harga Barang = " + cart.hargaBarang + " | Harga Total Barang = "+cart.price);
        }

        Console.WriteLine("Total Bayar = " + totalHarga());
    }
    public void kasir()
    {
        Console.Write("Pilih ID Barang = ");
        inputIdBarang = Console.ReadLine();
        Console.Write("Pilih Qty Barang = ");
        inputQtyBarang = Console.ReadLine();

        var inIdBarang = int.Parse(inputIdBarang);
        var inQtyBarang = int.Parse(inputQtyBarang);

        var namaBarang = listItem[inIdBarang-1].namaBarang;
        var hargaBarang = listItem[inIdBarang-1].hargaSatuan;
        var hargaBarangAfterDisc = listItem[inIdBarang - 1].hargaSatuan;

        var disc = 0;

        if (inQtyBarang > 5)
        {
            disc = 20000;
            hargaBarang = hargaBarang - disc;
        }

        var price = inQtyBarang * hargaBarang;


        var cart = new listCart
        {
            idBarang = inIdBarang,
            qty = inQtyBarang,
            hargaBarang = hargaBarang,
            price = inQtyBarang * hargaBarang,
        };
        listCarts.Add(cart);

        Console.Write("Ingin menambah lagi item yang dibeli? (Y/N) ");
        inputLanjutan = Console.ReadLine();
    }
    public decimal totalHarga()
    {
        decimal totalBayar = 0.0m;
        foreach (var item in listCarts)
        {
            totalBayar += item.price;
        }

        if (totalBayar > 500000)
        {
            decimal dics = 0.1m;
            totalBayar = (totalBayar - (totalBayar * dics));
        }

        return totalBayar;
    }
    public class listItemBarang
    {
        public int idBarang { get; set; }
        public string namaBarang { get; set; }
        public int hargaSatuan { get; set; }
    }

    public class listCart
    {
        public int idBarang { get; set; }
        public int qty { get; set; }
        public int hargaBarang { get; set; }
        public int price { get; set; }
    }

    public void setListBarang()
    {
        for (int i = 1; i <= 5; i++)
        {
            var item = new listItemBarang
            {
                idBarang = i,
                namaBarang = "Makanan " + i,
                hargaSatuan = 100000 * i,
            };
            listItem.Add(item);
        }
    }

    public void getList()
    {
        Console.WriteLine("List Barang");
        
        var no = 1;
        foreach (var itemBarang in listItem)
        {
            Console.WriteLine(no + ". [" + itemBarang.idBarang + "] " + itemBarang.namaBarang + " - " + itemBarang.hargaSatuan);
            no++;
        }

    }
}


