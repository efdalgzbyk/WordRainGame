using System;
using System.Windows.Forms;
using WordRainGame.Data;
using WordRainGame.Models;

namespace WordRainGame.Forms
{
    public partial class FormAna : Form
    {
        private readonly OturumBilgisi _oturum;
        public FormAna(Models.OturumBilgisi oturum) //oturum args yerlestiriyoruz..
        {
            InitializeComponent();
            _oturum = oturum;
        }




    }
}
