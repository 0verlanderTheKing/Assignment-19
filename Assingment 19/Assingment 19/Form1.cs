using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assingment_19
{
    public partial class Form1 : Form
    {
        private Dictionary<char, string> wordBank;

        public Form1()
        {
            InitializeComponent();
            morseCode();
        }

        private void morseCode()
        {
            wordBank = new Dictionary<char, string>() {
                { ' ', "space" }, { ',', "--..--" }, { '.', ".-.-.-" }, { '?', "..--.." }, { '/', "-..-." }, { '@', ".--.-." }, { '0', "-----" }, { '1', ".----" }, { '2', "..---" }, { '3', "...--" }, { '4', "....-" }, { '5', "....." }, { '6', "-...." }, { '7', "--..." }, { '8', "---.." }, { '9', "----." }, { 'A', ".-" }, { 'B', "-..." }, { 'C', "-.-." }, { 'D', "-.." }, { 'E', "." }, { 'F', "..-." }, { 'G', "--." }, { 'H', "...." }, { 'I', ".." }, { 'J', ".---" }, { 'K', "-.-" }, { 'L', ".-.." }, { 'M', "--" }, { 'N', "-." }, { 'O', "---" }, { 'P', ".--." }, { 'Q', "--.-" }, { 'R', ".-." }, { 'S', "..." }, { 'T', "-" }, { 'U', "..-" }, { 'V', "...-" }, { 'W', ".--" }, { 'X', "-..-" }, { 'Y', "-.--" }, { 'Z', "--.." }
             };
        private void calculateButton_Click(object sender, EventArgs e)
        {
            string input = inputTextBox.Text.ToUpper();
            string morseCode = translate(input);
            total.Text = morseCode;

        }

        private string translate(string text)
        {
            StringBuilder morseResult = new StringBuilder();

            foreach (char c in text)
            {
                if (wordBank.ContainsKey(c))
                {
                    morseResult.Append(wordBank[c]);
                    morseResult.Append(" ");
                }
            }

            morseResult.ToString();
           
        }
    }
}
