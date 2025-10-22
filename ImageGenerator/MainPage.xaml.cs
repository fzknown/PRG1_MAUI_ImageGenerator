using System.Diagnostics;

namespace ImageGenerator;

public partial class MainPage : ContentPage
{
    static private bool _isFavorite;
    public class ImageItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    private List<ImageItem> ImageList = new()
    {
        new ImageItem { Name="image1", Description="Man" },
        new ImageItem { Name="image2", Description="Bird" },
        new ImageItem { Name="image3", Description="Big cat" },
        new ImageItem { Name="image4", Description="Autumn road" },
        new ImageItem { Name="image5", Description="Flowergirl" },
    };

    private Random random = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private void ImageOnClicked(object sender, EventArgs e)
    {
        ShowImageAndText();
    }

    private void ShowImageAndText()
    {
            var item = ImageList[random.Next(ImageList.Count)];

        Debug.WriteLine(item.Name + ": " + item.Description);

        string showKey = GetImageFileEnding(item.Name);

        ShowGallery.Source = showKey;
        ImageText.Text = item.Description;
    }

    private string GetImageFileEnding(string imageKey)
    {
#if WINDOWS
        return imageKey + ".jpg";
#else
        return imageKey;
#endif
    }

    private void OnFavoriteClicked(object sender, EventArgs e)
    {
        _isFavorite = !_isFavorite;

        if (_isFavorite)
        {
            FavoriteButton.Source = new FontImageSource
            {
                Glyph = "\ue87d",
                FontFamily = "MaterialIcons",
                Size = 32,
                Color = Colors.Red
            };
        }
        else
        {
            FavoriteButton.Source = new FontImageSource
            {
                Glyph = "\ue87e",
                FontFamily = "MaterialIcons",
                Size = 32,
                Color = Colors.Gray
            };
        }
    }
}
