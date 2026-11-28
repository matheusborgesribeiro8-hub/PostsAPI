using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Models;

namespace MauiApp1.ViewModels;

public partial class PostsViewModel : ObservableObject
{
    private readonly HttpClient _httpClient = new();

    [ObservableProperty]
    private ObservableCollection<Post> posts = new();

    [RelayCommand]
    public async Task CarregarPostsAsync()
    {
        var json = await _httpClient.GetStringAsync("https://jsonplaceholder.typicode.com/posts");
        var opcoes = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var lista = JsonSerializer.Deserialize<List<Post>>(json, opcoes);

        Posts.Clear();
        if (lista != null)
        {
            foreach (var post in lista)
                Posts.Add(post);
        }
    }
}
