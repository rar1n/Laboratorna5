using System.ComponentModel;
using System.Globalization;

namespace laboratorna5
{
    public partial class Form1 : Form
    {
        int[] arr;
        int[] sArr;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnG_Click(object sender, EventArgs e)
        {
            int N = (int)(20 + 0.6 * 2);
            arr = new int[N];
            Random rnd = new Random();
            for (int i = 0; i < N; i++)
            {
                arr[i] = rnd.Next(10, 101);
                lbP.Items.Add(arr[i]);
            }
            lbP.Items.Clear();
            foreach (var i in arr)
            {
                lbP.Items.Add(i);
            }
            lbS.Items.Clear();
        }

        private void btnS_Click(object sender, EventArgs e)
        {
            if (arr == null || arr.Length == 0)
            {
                MessageBox.Show("Спочатку згенеруйте масив");
                return;
            }
            sArr = (int[])arr.Clone();
            ssort(sArr);
            lbS.Items.Clear();
            foreach (var n in sArr)
            {
                lbS.Items.Add(n);
            }
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            if (sArr == null)
            {
                MessageBox.Show("Спочатку відсортуйте масив");
                return;
            }
            if (int.TryParse(tbK.Text, out int k))
            {
                int c = BinaryS(sArr, k);
                lbResult.Text = c > 0
                    ? $"Бінарний пошук: \nКлючове значення {k} знайдено {c} разів"
                    : $"Бінарний пошук: \nКлючове значення {k} не знайден";
            }
        }

        private void btnP_Click(object sender, EventArgs e)
        {
            if (arr == null)
            {
                MessageBox.Show("Спочатку згенеруйте масив");
                return;
            }
            if (int.TryParse(tbK.Text, out int k))
            {
                int c = LinearS(arr, k);
                lbResult.Text = c > 0
                    ? $"Послідовний пошук: \nКлючове значення {k} знайдено {c} разів"
                    : $"Послідовний пошук: \nКлючове значення {k} не знайдено";
            }
        }
        private void ssort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n; i++)
            {
                int minI = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minI])
                    {
                        minI = j;
                    }
                }
                int t = arr[i];
                arr[i] = arr[minI];
                arr[minI] = t;
            }
        }
        
        private int LinearS(int[] arr, int k)
        {
            int c = 0;
            foreach (var i in arr)
            {
                if (i == k)
                {
                    c++;
                }
            }
            return c;
        }
        
        private int BinaryS(int[] arr, int k)
        {
            int l = 0;
            int r = arr.Length - 1;
            int c = 0;
            while (l <= r)
            {
                int m = (l + r) / 2;
                if (arr[m] == k)
                {
                    c++;
                    int i = m - 1;
                    while (i >= 0 && arr[i] == k)
                    {
                        c++;
                        i--;
                    }
                    i = m + 1;
                    while (i < arr.Length && arr[i] == k)
                    {
                        c++;
                        i++;
                    }
                    break;
                }
                else if (arr[m] < k)
                {
                    l = m + 1;
                }
                else
                {
                    r = m - 1;
                }
            }
            return c;
        }
    }
}
