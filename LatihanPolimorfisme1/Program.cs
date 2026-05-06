//LatihanPolimorfisme1
ImageProcessor imageProcessor = new ImageProcessor();

imageProcessor.Resize(-20);
imageProcessor.Resize(80);
imageProcessor.Resize(100);
imageProcessor.Resize(200);
imageProcessor.Resize(200, 400);
imageProcessor.Resize("A3");
public class ImageProcessor
{
    public void Resize(int persen)
    {
        if (persen <= 0)
        {
            Console.WriteLine("Error! presentase tidak boleh nol atau negatif");
        }
        else if (persen < 100)
        {
            Console.WriteLine($"Mengecilkan gambar sebesar {persen}%");
        }
        else if (persen > 100)
        {
            Console.WriteLine($"Memperbesar gambar sebesar {persen}%");
        }
        else
        {
            Console.WriteLine("Ukuran tetap (100%)! Tidak ada perubahan");
        }
    }
    public void Resize(int lebar, int tinggi)
    {
        Console.WriteLine($"Mengubah ukuran gambar menjadi {lebar} px X {tinggi} px ");
    }
    public void Resize(string ukuranKertas)
    {
        Console.WriteLine($"Menyesuaikan format menjadi kertas {ukuranKertas}");
    }
}