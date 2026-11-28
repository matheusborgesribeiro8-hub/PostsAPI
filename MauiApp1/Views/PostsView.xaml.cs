using MauiApp1.ViewModels;

namespace MauiApp1.Views;

public partial class PostsView : ContentPage
{
    public PostsView()
    {
        InitializeComponent();
        BindingContext = new PostsViewModel();
    }
}
