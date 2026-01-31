namespace PassGen
{
    public partial class Form1 : Form
    {
        private int len;
        public Form1()
        {
            InitializeComponent();
            passLen.KeyDown += new KeyEventHandler(passLen_KeyDown);
            this.AcceptButton = gen;
        }      


        private void button1_Click(object sender, EventArgs e)
        {
            if (passLen.Text.Equals(""))
            {
                passLen.Text = "8";
            }
            len = Convert.ToInt16(passLen.Text);
            if (len < 8)
            {
                len = 8;
                passLen.Text = Convert.ToString(len);

            }
            else if (len > 30)
            {
                len = 30;
                passLen.Text = Convert.ToString(len);
            }
            textBoxPassword.Text = getPassword(len);
        }  

        public static string getPassword(int len)
        {
            char[] password = new char[len];
            int[] result = new int[password.Length];
            int[] random = new int[password.Length];
            char[] symbols = {'!', '#', '$', '%', '&', '(', ')', '*', '+', '-', ':', ';', '/',
             '|', '?', '@', '^', '~', '[', ']', '{', '}', '<', '>', '='};
            bool isNumber = false;
            bool isUpCase = false;
            bool isDCase = false;
            bool isSymbol = false;

            for (int i = 0; i < random.Length; i++)
            {
                if ((i == random.Length - 3 || i == random.Length - 2 || i == random.Length - 1) &&
                        (isNumber == false || isDCase == false || isUpCase == false || isSymbol == false))
                {
                    if (isNumber == false)
                    {
                        random[i] = 0;
                        isNumber = true;
                    }
                    if (isUpCase == false)
                    {
                        random[i] = 1;
                        isUpCase = true;
                    }
                    if (isDCase == false)
                    {
                        random[i] = 2;
                        isDCase = true;
                    }
                    if (isSymbol == false)
                    {
                        random[i] = 3;
                        isSymbol = true;
                    }
                }
                else
                    random[i] = new Random().Next(4);
                switch (random[i])
                {
                    case 0:
                        result[i] = new Random().Next(48, 58);
                        isNumber = true;
                        break;
                    case 1:
                        result[i] = new Random().Next(65, 91);
                        isUpCase = true;
                        break;
                    case 2:
                        result[i] = new Random().Next(97, 123);
                        isDCase = true;
                        break;
                    case 3:
                        result[i] = symbols[new Random().Next(0, symbols.Length - 1)];
                        isSymbol = true;
                        break;
                }
                password[i] = (char)result[i];
            }
            return new String(password);

        }

        private void copy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPassword.Text);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void passLen_KeyDown(object sender, KeyEventArgs e)
        {            
            if (e.KeyCode == Keys.Enter)
            {
                button1_Click(sender, e);
            }
        }
    }
}
