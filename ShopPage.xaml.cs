using CIghiAnaLab7.Models;
using Microsoft.Maui.Devices.Sensors;
using Plugin.LocalNotification;

namespace CIghiAnaLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        try
        {
            var shop = (Shop)BindingContext;

            if (shop == null || string.IsNullOrWhiteSpace(shop.Adress))
            {
                await DisplayAlert("Eroare",
                    "Introdu o adresă înainte de a căuta pe hartă.",
                    "OK");
                return;
            }

            var locations = await Geocoding.GetLocationsAsync(shop.Adress);
            var shopLocation = locations?.FirstOrDefault();

            if (shopLocation == null)
            {
                await DisplayAlert("Eroare",
                    "Adresa nu a putut fi localizată.",
                    "OK");
                return;
            }

            var options = new MapLaunchOptions
            {
                Name = "Magazinul meu preferat"
            };

            var myLocation = await Geolocation.GetLocationAsync();

            if (myLocation != null)
            {
                var distance = myLocation.CalculateDistance(
                    shopLocation,
                    DistanceUnits.Kilometers);

                if (distance < 5)
                {
                    var request = new NotificationRequest
                    {
                        Title = "Ai de facut cumparaturi in apropiere!",
                        Description = shop.Adress,
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = DateTime.Now.AddSeconds(1)
                        }
                    };

                    await LocalNotificationCenter.Current.Show(request);
                }
            }

            await Map.OpenAsync(shopLocation, options);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }

    // ✅ METODĂ SEPARATĂ, CORECTĂ
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        if (shop == null || shop.ID == 0)
        {
            await DisplayAlert("Info",
                "Magazinul nu este salvat încă.",
                "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Confirmare",
            "Sigur vrei să ștergi acest magazin?",
            "Da",
            "Nu");

        if (!confirm)
            return;

        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    }
}
