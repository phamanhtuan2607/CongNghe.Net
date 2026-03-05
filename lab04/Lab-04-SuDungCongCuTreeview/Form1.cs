namespace Lab_04_SuDungCongCuTreeview
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            treeView1.ImageList = imageIcons;
            TreeNode goc = treeView1.Nodes.Add("Ký tự đặc biệt");
            goc.ImageIndex = 1; // dựa trên index của image list (bắt đầu từ 0)
            goc.SelectedImageIndex = 1;

            TreeNode nodeCong = goc.Nodes.Add("(+)");
            TreeNode nodeTru = goc.Nodes.Add("(-)");
            TreeNode nodeNhan = goc.Nodes.Add("(*)");
            TreeNode nodeChia = goc.Nodes.Add("(/)");

            nodeCong.ImageIndex = 9;
            nodeTru.ImageIndex = 9;
            nodeNhan.ImageIndex = 9;
            nodeChia.ImageIndex = 9;

            nodeCong.SelectedImageIndex = 10;
            nodeTru.SelectedImageIndex = 10;
            nodeNhan.SelectedImageIndex = 10;
            nodeChia.SelectedImageIndex = 10;

            TreeNode gockytu = treeView1.Nodes.Add("Ký tự");
            gockytu.ImageIndex = 1;
            gockytu.SelectedImageIndex = 1;

            for(char i = 'a'; i <= 'z'; i++)
            {
                TreeNode kt = gockytu.Nodes.Add(i + "");
                kt.ImageIndex = 9;
                kt.SelectedImageIndex = 10;
            }

            TreeNode gocdayso = treeView1.Nodes.Add("Dãy số");
            gocdayso.ImageIndex = 1;
            gocdayso.SelectedImageIndex = 1;

            for (int i = 0; i <= 9; i++)
            {
                TreeNode kt = gocdayso.Nodes.Add(i + "");
                kt.ImageIndex = 9;
                kt.SelectedImageIndex = 10;
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
    }
}
