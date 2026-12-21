using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;

namespace Apps2Samsung.Mobile.Pages;

public partial class InstallCompletePage : ContentPage
{
	private const string KoFiUrl = "https://ko-fi.com/eclex";
	private const string TelegramBotUrl = "https://t.me/donacion_eclextv_bot";
	private bool _showingBinance;

	/// <param name="note">One more line under the message, such as why the app went in as a separate
	/// app (#1028); null for none.</param>
	public InstallCompletePage(string appName, string? note = null)
	{
		InitializeComponent();
		MessageLabel.Text = $"¡{appName} se instaló correctamente!";
		NoteLabel.Text = note;
		NoteLabel.IsVisible = !string.IsNullOrWhiteSpace(note);

		ShowKofi();
	}

	private void ShowKofi()
	{
		_showingBinance = false;
		QrImage.Source = ImageSource.FromStream(_ => FileSystem.OpenAppPackageFileAsync("kofi_qr.png"));
		QrCaptionLabel.Text = "ko-fi.com/eclex · Tarjeta / PayPal";
		PrimaryActionBtn.Text = "Abrir Ko-fi";
		KofiTabBtn.Opacity = 1.0;
		BinanceTabBtn.Opacity = 0.65;
	}

	private void ShowBinance()
	{
		_showingBinance = true;
		QrImage.Source = ImageSource.FromStream(_ => FileSystem.OpenAppPackageFileAsync("binance_qr.png"));
		QrCaptionLabel.Text = "Binance Pay · EclexTv";
		PrimaryActionBtn.Text = "Abrir Bot Telegram";
		KofiTabBtn.Opacity = 0.65;
		BinanceTabBtn.Opacity = 1.0;
	}

	private void OnSelectKofiTab(object? sender, EventArgs e) => ShowKofi();

	private void OnSelectBinanceTab(object? sender, EventArgs e) => ShowBinance();

	private async void OnKoFiClicked(object? sender, EventArgs e)
	{
		try { await Launcher.OpenAsync(_showingBinance ? TelegramBotUrl : KoFiUrl); }
		catch { /* no browser / cancelled */ }
		await Navigation.PopModalAsync();
	}

	private async void OnTelegramClicked(object? sender, EventArgs e)
	{
		try { await Launcher.OpenAsync(TelegramBotUrl); }
		catch { /* no telegram / browser */ }
	}

	private async void OnCloseClicked(object? sender, EventArgs e) =>
		await Navigation.PopModalAsync();
}
