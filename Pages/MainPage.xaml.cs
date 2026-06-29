using EJERCICIOAnh6932077.Models;
using EJERCICIOAnh6932077.PageModels;

namespace EJERCICIOAnh6932077.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}