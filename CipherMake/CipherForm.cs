using CipherDarkedge;

namespace CipherMake
{
    public partial class CipherForm : Form
    {
        public CipherForm()
        {
            InitializeComponent();
        }

        private void picSssh_Click(object sender, EventArgs e)
        {
            // send orders to the dll to encrypt the text
            CipherCore welldeep = new CipherCore();
            string inputText = txtInput.Text;
            string outputText = welldeep.Encrypt(inputText);
            txtOutput.Text = outputText;

        }

        private void CipherForm_Load(object sender, EventArgs e)
        {
            picSssh.SendToBack();
        }

        private void btnUnseal_Click(object sender, EventArgs e)
        {
            // send orders to the dll to decrypt the text
            CipherCore welldeep = new CipherCore();
            string inputText = txtInput.Text;
            string outputText = welldeep.Decrypt(inputText);
            txtOutput.Text = outputText;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
