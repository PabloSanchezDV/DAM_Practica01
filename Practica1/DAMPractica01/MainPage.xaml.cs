
namespace DAMPractica01
{
    using System.Windows.Input;
    using TicTacToe;
    public partial class MainPage : ContentPage
    {
        TicTacToe ticTacToe;

        public MainPage()
        {
            InitializeComponent();
            InicializarJuego();
        }

        void InicializarJuego()
        {
            ticTacToe = new TicTacToe();

        }

        public void JugarCasilla(int columna, int fila)
        {

        }
        

        public void CasillaPulsada(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            var param = button.CommandParameter;
            VictoriasXLabel.Text = param.ToString();

        }
    }
}
