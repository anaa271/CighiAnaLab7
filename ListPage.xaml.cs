using CIghiAnaLab7.Models;

namespace CIghiAnaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.Now;

        var selectedShop = ShopPicker.SelectedItem as Shop;
        if (selectedShop != null)
        {
            slist.ShopID = selectedShop.ID;
        }

        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }


    async void OnDeleteButtonClicked(object sender, EventArgs e)
	{
		var slist = (ShopList)BindingContext;
		await App.Database.DeleteShopListAsync(slist);
		await Navigation.PopAsync();
    }

	async void OnDeleteItemClicked(object sender, EventArgs e)
	{
        var selected = listView.SelectedItem as Product;

        if (selected == null)
        {
            await DisplayAlert("Error", "Please select an item to delete.", "OK");
            return;
        }

        var shopl = (ShopList)BindingContext;

        var lpList = await App.Database.GetListProductsAsync(shopl.ID);
        var lpToDelete = lpList.FirstOrDefault(p => p.ID == selected.ID);

        if (lpToDelete != null)
        {
            var listProduct = new ListProduct
            {
                ShopListID = shopl.ID,
                ProductID = selected.ID
            };

            await App.Database.DeleteListProductAsync(listProduct);
        }
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
}