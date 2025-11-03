using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiArbol
{
    public partial class FrmArbol : Form
    {
        public FrmArbol()
        {
            InitializeComponent();
        }

        private void tvArbol_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if(e.Node == treeView1.SelectedNode)
            {
                e.Graphics.FillRectangle(Brushes.BlueViolet, e.Bounds);
                TextRenderer

            }
        }
    }
}
