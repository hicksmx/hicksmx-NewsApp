using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsDetailPage : ContentPage
{
    private Article _article;

    public NewsDetailPage(Article article)
    {
        InitializeComponent();
        _article = article;
        Title = "News Details";
        BindArticle();
    }

    private void BindArticle()
    {
        if (_article == null)
            return;

        MainImage.Source = _article.Image;
        TitleLabel.Text = _article.Title;
        ContentLabel.Text = !string.IsNullOrEmpty(_article.Content) ? _article.Content : _article.Description;
    }
}
