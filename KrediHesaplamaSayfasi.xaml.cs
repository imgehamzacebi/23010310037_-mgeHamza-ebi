namespace GorselProgramlamaOdev;

public partial class KrediHesaplamaSayfasi : ContentPage
{
    public KrediHesaplamaSayfasi()
    {
        InitializeComponent();

        
        if (pickerKrediTuru.Items.Count > 0)
        {
            pickerKrediTuru.SelectedIndex = 0;
        }
    }

   
    private void sliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
    
        // Deðeri tam sayýya çevirip yazdýrýyoruz.
        int vade = (int)e.NewValue;
        labelVade.Text = $"Vade (Ay): {vade}";
    }

   
    /// "Hesapla" butonuna týklandýðýnda bu fonksiyon çalýþýr.
    
    private void btnHesapla_Clicked(object sender, EventArgs e)
    {
        
        if (!double.TryParse(entryTutar.Text, out double tutar) || tutar <= 0)
        {
            DisplayAlert("Hata", "Lütfen geçerli bir kredi tutarý girin.", "Tamam");
            return;
        }

        if (!double.TryParse(entryFaizOrani.Text, out double aylikFaizOrani) || aylikFaizOrani <= 0)
        {
            DisplayAlert("Hata", "Lütfen geçerli bir aylýk faiz oraný girin (Örn: 1.39).", "Tamam");
            return;
        }

        //  Null hatasýný engellemek için bu kontrol 
        if (pickerKrediTuru.SelectedItem == null)
        {
            DisplayAlert("Hata", "Lütfen bir kredi türü seçin.", "Tamam");
            return;
        }

        // Seçilen kredi türünü ve vadeyi al
        string krediTuru = pickerKrediTuru.SelectedItem.ToString();
        int vade = (int)sliderVade.Value;

        // Vergi Oranlarýný Belirle
        double BSMV = 0;
        double KKDF = 0;

        switch (krediTuru)
        {
            case "Ýhtiyaç Kredisi":
                BSMV = 0.15; 
                KKDF = 0.15; 
                break;
            case "Taþýt Kredisi":
                BSMV = 0.05; 
                KKDF = 0.15; 
                break;
            case "Konut Kredisi":
                BSMV = 0.0; 
                KKDF = 0.0; 
                break;
            case "Ticari Kredi":
                BSMV = 0.05; 
                KKDF = 0.0;  
                break;
        }

        // Hesaplamalar
        double Oran = aylikFaizOrani / 100.0;
        double brutFaiz = Oran * (1 + BSMV + KKDF);

        // Formül: Tutar * [ (brutFaiz * (1+brutFaiz)^Vade) / ( (1+brutFaiz)^Vade - 1) ]
        double ustTaraf = brutFaiz * Math.Pow(1 + brutFaiz, vade);
        double altTaraf = Math.Pow(1 + brutFaiz, vade) - 1;

        double aylikTaksit;
        if (altTaraf == 0)
        {
            // Eðer faiz oraný 0 ise,anapara / vade
            aylikTaksit = tutar / vade;
        }
        else
        {
            aylikTaksit = tutar * (ustTaraf / altTaraf);
        }

        double toplamOdeme = aylikTaksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        //  Sonuçlarý Ekrana Yazdýr
        labelSonucAylikTaksit.Text = $"Aylýk Taksit: {aylikTaksit.ToString("N2")} TL";
        labelSonucToplamOdeme.Text = $"Toplam Ödeme: {toplamOdeme.ToString("N2")} TL";
        labelSonucToplamFaiz.Text = $"Toplam Faiz: {toplamFaiz.ToString("N2")} TL";
    }


} 