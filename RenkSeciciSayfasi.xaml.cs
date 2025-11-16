namespace GorselProgramlamaOdev;

public partial class RenkSeciciSayfasi : ContentPage
{
    // Rastgele sayýlar üretmek için bir 'Random' nesnesi
    private Random random = new Random();

    public RenkSeciciSayfasi()
    {
        InitializeComponent();

        // Sayfa ilk açýldýðýnda varsayýlan rengi (siyah) ayarla
        UpdateColor();
    }

    
    /// Kýrmýzý, Yeþil veya Mavi slider'lardan biri bile hareket etse bu fonksiyon çalýþýr.
    
    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        // Sayfa yüklendiyse rengi güncelle
        if (IsLoaded)
        {
            UpdateColor();
        }
    }

   
    /// "Kopyala" butonuna basýldýðýnda çalýþýr.
   
    private async void btnKopyala_Clicked(object sender, EventArgs e)
    {
        // O anki renk kodunu etiketten al
        string renkKodu = labelHexColor.Text;

       
        await Clipboard.SetTextAsync(renkKodu);

       
        await DisplayAlert("Kopyalandý", $"{renkKodu} rengi panoya kopyalandý.", "Tamam");
    }

    
    /// "Rastgele Renk" butonuna basýldýðýnda çalýþýr.
    
    private void btnRastgele_Clicked(object sender, EventArgs e)
    {
        // 0 ile 255 arasýnda rastgele 3 sayý üret
        int red = random.Next(0, 256);
        int green = random.Next(0, 256);
        int blue = random.Next(0, 256);

        // Slider'larýn deðerlerini bu rastgele sayýlarla güncelle
       
        sliderRed.Value = red;
        sliderGreen.Value = green;
        sliderBlue.Value = blue;
    }

    
    /// Slider'lardan deðerleri okur, etiketleri ve renkleri günceller.
   
    private void UpdateColor()
    {
        
        int red = (int)sliderRed.Value;
        int green = (int)sliderGreen.Value;
        int blue = (int)sliderBlue.Value;

        
        labelRed.Text = $"Kýrmýzý: {red}";
        labelGreen.Text = $"Yeþil: {green}";
        labelBlue.Text = $"Mavi: {blue}";

        Color color = Color.FromRgb(red, green, blue);

        
        string hexColor = $"#{red:X2}{green:X2}{blue:X2}";

        
        labelHexColor.Text = hexColor;

        
        boxColorDisplay.Color = color;

        
        mainLayout.BackgroundColor = color;
    }

} 