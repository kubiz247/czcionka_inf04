namespace czcionka_inf04
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }
        int id = 0;
        private void OnCounterClicked(object? sender, EventArgs e)
        {
            string[] tekscik = { "Dzień dobry", "Good morning", "Buenos Dias" };
            if (id > 2)
            {
                id = 0;
                czcionkaRozmiar.Text = tekscik[id];
                id++;
            }
            else if (id <= 2)
            {
                czcionkaRozmiar.Text = tekscik[id];
                id++;
            }
        }
        private void OnSliderRozmiarValueChanged(object sender, ValueChangedEventArgs e)
        {
            czcionkaRozmiar.FontSize = sliderRozmiar.Value;
            rozmiar.Text = String.Format("Rozmiar: {0}", (int)sliderRozmiar.Value);
        }
    }
}
