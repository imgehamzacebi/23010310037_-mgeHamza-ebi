namespace GorselProgramlamaOdev;

public partial class VkiHesaplamaSayfasi : ContentPage
{
    public VkiHesaplamaSayfasi()
    {
        InitializeComponent();

        
        HesaplaVki();
    }

    /// Hem Kilo hem de Boy slider'ý hareket ettiðinde bu tek fonksiyon çalýþýr.
    
    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        
        if (IsLoaded)
        {
            HesaplaVki();
        }
    }

    private void HesaplaVki()
    {
        // Slider'lardan güncel deðerleri
        double kilo = sliderKilo.Value;
        double boyCm = sliderBoy.Value;

        
        labelKilo.Text = $"Kilonuz (kg): {kilo:F0}";
        labelBoy.Text = $"Boyunuz (cm): {boyCm:F0}";

        // VKÝ Hesapla
        // Boy'u cm'den metreye çeviriyoruz
        double boyMetre = boyCm / 100.0;

        // Boy 0 ise 'sýfýra bölme' hatasý almamak için kontrol
        if (boyMetre == 0) return;

        double vki = kilo / (boyMetre * boyMetre);

        string durum = GetVkiDurum(vki);

        
        labelVkiSonuc.Text = $"VKÝ: {vki:F2}";
        labelVkiDurum.Text = durum;
    }


    private string GetVkiDurum(double vki)
    {
        if (vki < 16)
            return "Ýleri Düzeyde Zayýf";
        else if (vki < 17) 
            return "Orta Düzeyde Zayýf";
        else if (vki < 18.5) 
            return "Hafif Düzeyde Zayýf";
        else if (vki < 25) 
            return "Normal Kilolu";
        else if (vki < 30) 
            return "Hafif Þiþman / Fazla Kilolu";
        else if (vki < 35) 
            return "1. Derecede Obez";
        else if (vki < 40) 
            return "2. Derecede Obez";
        else 
            return "3. Derecede Obez";
    }

} 