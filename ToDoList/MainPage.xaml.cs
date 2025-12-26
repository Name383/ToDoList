namespace ToDoList
{
    ///главная страница приложения ToDoList
    public partial class MainPage : ContentPage
    {
        ///инициализирует компоненты и устанавливает ViewModel в качестве контекста данных
        public MainPage()
        {
            InitializeComponent();
            //установка ViewModel для привязки данных(связка интерфейса с viewmodel, чтобы они могли 'общаться')
            BindingContext = new ToDoViewModel();
        }
    }
}
