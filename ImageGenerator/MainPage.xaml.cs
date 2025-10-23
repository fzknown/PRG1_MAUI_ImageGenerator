using System.Diagnostics;

namespace ImageGenerator;

public partial class MainPage : ContentPage
{
    static private bool _isFavorite;

    private Stack<ImageItem> FavoriteStack = new();

    private ImageItem currentItem;

    public class ImageItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    private List<ImageItem> ImageList = new()
    {
        new ImageItem { Name="image1", Description="Två höga bergstoppar med granträd i förgrunden vid solnedgång" },
        new ImageItem { Name="image2", Description="Vatten som forsar över stora stenar i en grönskande miljö" },
        new ImageItem { Name="image3", Description="Ett hus vid en spegelblank fjord med snötäckta berg i bakgrunden" },
        new ImageItem { Name="image4", Description="Blommande träd med rosa blommor i närbild" },
        new ImageItem { Name="image5", Description="Solnedgång över palmer och en solig strand" },
        new ImageItem { Name="image6", Description="Flygfoto över en slingrande väg genom höstfärgad skog" },
        new ImageItem { Name="image7", Description="Snötäckta berg och en dalgång med klarblå himmel" },
        new ImageItem { Name="image8", Description="Dykare under vatten med fenor och utrustning, blått hav runt" },
        new ImageItem { Name="image9", Description="Högt skyskrapa i stad upplyst på kvällen" },
        new ImageItem { Name="image10", Description="Solnedgång över havet med vågor mot horisonten" }
    };

    private Random random = new();

    public MainPage()
    {
        InitializeComponent();
        ShowImageAndText();
    }

    private void ImageOnClicked(object sender, EventArgs e)
    {
        ShowImageAndText();
    }

    private void ShowImageAndText()
    {
        currentItem = ImageList[random.Next(ImageList.Count)];

        Debug.WriteLine(currentItem.Name + ": " + currentItem.Description);

        string showKey = GetImageFileEnding(currentItem.Name);

        ShowGallery.Source = showKey;
        ImageText.Text = currentItem.Description;

        _isFavorite = FavoriteStack.Contains(currentItem);
        UpdateFavoriteButton();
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
        if (currentItem == null)
            return;

        _isFavorite = !_isFavorite;

        if (_isFavorite)
        {
            FavoriteStack.Push(currentItem);
        }
        else
        {
            var tempStack = new Stack<ImageItem>();
            while (FavoriteStack.Count > 0)
            {
                var itm = FavoriteStack.Pop();
                if (itm != currentItem)
                    tempStack.Push(itm);
            }
            while (tempStack.Count > 0)
                FavoriteStack.Push(tempStack.Pop());
        }

        UpdateFavoriteButton();
    }

    private void UpdateFavoriteButton()
    {
        FavoriteButton.Source = new FontImageSource
        {
            Glyph = _isFavorite ? "\ue87d" : "\ue87e",
            FontFamily = "MaterialIcons",
            Size = 32,
            Color = _isFavorite ? Colors.Red : Colors.Gray
        };
    }
}
