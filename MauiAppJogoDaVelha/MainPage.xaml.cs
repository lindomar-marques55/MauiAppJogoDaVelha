namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
      
        string player = "X";
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if(player == "X")
            {
                button.Text = "X";
                button.IsEnabled = false;
                player = "O";
            }
            else
            {
                button.Text = "O";
                button.IsEnabled = false;
                player = "X";
            }
            if (btn10.Text== "X" && btn11.Text=="X" && btn12.Text=="X")
            {
               DisplayAlert("Resultado", "Jogador X venceu!", "OK");
                ResetGame(sender, e);
            }

        }
        void ResetGame(object sender, EventArgs e)
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";
            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";
            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";
            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;
                
            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;

            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;
                
            player = "X";
        }
    }

}
