using System.Net.Http.Headers;

namespace ReceiptMobile;

public partial class MainPage : ContentPage
{
	HttpClient client = new();

	public MainPage()
	{
		InitializeComponent();

		// ⚠️ URL backend Aspire
		client.BaseAddress = new Uri("https://localhost:7379");
	}

	async void ScanClicked(object sender, EventArgs e)
	{
		try
		{
			var imageStream =
				await cameraView.CaptureImage(CancellationToken.None);

			if (imageStream == null)
				return;

			using var form = new MultipartFormDataContent();

			var content = new StreamContent(imageStream);
			content.Headers.ContentType =
				new MediaTypeHeaderValue("image/jpeg");

			form.Add(content, "image", "receipt.jpg");

			resultLabel.Text = "Scan en cours...";

			var response = await client.PostAsync("/scan", form);

			var json = await response.Content.ReadAsStringAsync();

			resultLabel.Text = json;
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Erreur", ex.Message, "OK");
		}
	}
}
