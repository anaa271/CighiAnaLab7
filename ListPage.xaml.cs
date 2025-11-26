using CIghiAnaLab7.Models;

namespace CIghiAnaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
	async void OnSaveButtonClicked(object sender, EventArgs e)
	{
		var slist = (ShopList)BindingContext;
		slist.Date = DateTime.Now;
		await App.Database.SaveItemAsync(slist);
		await Navigation.PopAsync();
    }

	async void OnDeleteButtonClicked(object sender, EventArgs e)
	{
		var slist = (ShopList)BindingContext;
		await App.Database.DeleteItemAsync(slist);
		await Navigation.PopAsync();
    }
}