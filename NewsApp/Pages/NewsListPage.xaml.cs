using NewsApp.Models;
using NewsApp.Services;
using System.Linq;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private readonly string _categoryName;
    private List<Article> _articles = new List<Article>();

    public NewsListPage(string categoryName)
    {
        InitializeComponent();
        _categoryName = categoryName;
        Title = _categoryName;
        TitleLabel.Text = _categoryName;
        LoadNewsForCategory();
    }

    private async void LoadNewsForCategory()
    {
        var api = new ApiService();
        try
        {
            var result = await api.GetNews(_categoryName);
            if (result?.Articles != null)
            {
                _articles = result.Articles;
                CvNewsList.ItemsSource = _articles;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Unable to load news. " + ex.Message, "OK");
        }
    }

    private async void CvNewsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var article = e.CurrentSelection.FirstOrDefault() as Article;
        if (article == null)
            return;

        await Navigation.PushAsync(new NewsDetailPage(article));

        ((CollectionView)sender).SelectedItem = null;
    }
}
