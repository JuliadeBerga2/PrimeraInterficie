using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sessio01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Grid elMeuGrid = new Grid();
            this.Content = elMeuGrid;

            Button elMeuButton = new Button();
            //elMeuGrid.Children.Add(elMeuButton);

            elMeuButton.Width = 150;
            elMeuButton.Height = 75;
            elMeuButton.Background = Brushes.Blue;



            WrapPanel elMeuWrapPanel = new WrapPanel();

            TextBlock txt1 = new TextBlock();

            txt1.Text = "Hola";
            txt1.Background = Brushes.Red;

            elMeuWrapPanel.Children.Add(txt1);


            TextBlock txt2 = new TextBlock();

            txt2.Text = "Clica";
            txt2.Background = Brushes.Yellow;

            elMeuWrapPanel.Children.Add(txt2);


            TextBlock txt3 = new TextBlock();

            txt3.Text = "Adeu";
            txt3.Background = Brushes.Green;

            elMeuWrapPanel.Children.Add(txt3);


            elMeuButton.Content = elMeuWrapPanel;


            elMeuGrid.Children.Add(elMeuButton);

        }
    }
}
