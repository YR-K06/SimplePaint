namespace SimplePaint
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Windows.Forms;
    using System.Drawing.Drawing2D;
    using System.IO;

    public partial class Form1 : Form
    {
        enum ToolType { Line, Rectangle, Circle }

        private Bitmap canvasBitmap;
        private Graphics canvasGraphics;
        private bool isDrawing = false;
        private Point startPoint;
        private Point endPoint;

        private ToolType currentTool = ToolType.Line;
        private Color currentColor = Color.Black;
        private int currentLineWidth = 2;

        private float zoom = 1.0f;

        public Form1()
        {
            InitializeComponent();

            panelCanvas.AutoScroll = true;

            canvasBitmap = new Bitmap(PicCanvas.Width, PicCanvas.Height);
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.Clear(Color.White);

            PicCanvas.MouseDown += PicCanvas_MouseDown;
            PicCanvas.MouseMove += PicCanvas_MouseMove;
            PicCanvas.MouseUp += PicCanvas_MouseUp;
            PicCanvas.Paint += PicCanvas_Paint;

            btnLine.Click += (s, e) => currentTool = ToolType.Line;
            btnRectangle.Click += (s, e) => currentTool = ToolType.Rectangle;
            btnCircle.Click += (s, e) => currentTool = ToolType.Circle;

            btnOpenFile.Click += btnOpenFile_Click;
            btnSaveFile.Click += btnSaveFile_Click;

            cmbColor.SelectedIndexChanged += cmbColor_SelectedIndexChanged;
            cmbColor.SelectedIndex = 0;

            trbLineWidth.Minimum = 1;
            trbLineWidth.Maximum = 10;
            trbLineWidth.Value = 2;
            trbLineWidth.ValueChanged += (s, e) => currentLineWidth = trbLineWidth.Value;

            // ⭐ 확대/축소 핵심 설정
            trbZoom.Minimum = 1;   // 0.1배
            trbZoom.Maximum = 50;  // 5.0배
            trbZoom.Value = 10;    // 1.0배
            trbZoom.ValueChanged += trbZoom_ValueChanged;
        }

        // Designer에 등록된 클릭 이벤트 핸들러가 없어서 빌드 에러가 발생함
        private void PicCanvas_Click(object sender, EventArgs e)
        {
            // 현재 클릭에 특별한 동작은 없음(필요하면 여기에 구현)
        }
        private Point GetRealPoint(Point p)
        {
            return new Point((int)(p.X / zoom), (int)(p.Y / zoom));
        }

        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            startPoint = GetRealPoint(e.Location);
        }

        private void PicCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            endPoint = GetRealPoint(e.Location);
            PicCanvas.Invalidate();
        }

        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;

            isDrawing = false;
            endPoint = GetRealPoint(e.Location);

            using (Pen pen = new Pen(currentColor, currentLineWidth))
            {
                DrawShape(canvasGraphics, pen, startPoint, endPoint);
            }

            PicCanvas.Invalidate();
        }

        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.ScaleTransform(zoom, zoom);
            e.Graphics.DrawImage(canvasBitmap, 0, 0);

            if (!isDrawing) return;

            using (Pen previewPen = new Pen(currentColor, currentLineWidth))
            {
                previewPen.DashStyle = DashStyle.Dash;
                DrawShape(e.Graphics, previewPen, startPoint, endPoint);
            }
        }

        private void DrawShape(Graphics g, Pen pen, Point p1, Point p2)
        {
            Rectangle rect = new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p1.X - p2.X),
                Math.Abs(p1.Y - p2.Y));

            switch (currentTool)
            {
                case ToolType.Line:
                    g.DrawLine(pen, p1, p2);
                    break;
                case ToolType.Rectangle:
                    g.DrawRectangle(pen, rect);
                    break;
                case ToolType.Circle:
                    g.DrawEllipse(pen, rect);
                    break;
            }
        }

        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbColor.SelectedIndex)
            {
                case 0: currentColor = Color.Black; break;
                case 1: currentColor = Color.Red; break;
                case 2: currentColor = Color.Blue; break;
                case 3: currentColor = Color.Green; break;
            }
        }

        private void trbZoom_ValueChanged(object sender, EventArgs e)
        {
            zoom = trbZoom.Value / 10.0f;

            PicCanvas.Width = (int)(canvasBitmap.Width * zoom);
            PicCanvas.Height = (int)(canvasBitmap.Height * zoom);

            PicCanvas.Invalidate();
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "이미지 파일 (*.png;*.jpg;*.bmp)|*.png;*.jpg;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (canvasGraphics != null) canvasGraphics.Dispose();
                if (canvasBitmap != null) canvasBitmap.Dispose();

                using (Image img = Image.FromFile(ofd.FileName))
                {
                    canvasBitmap = new Bitmap(img);
                }

                canvasGraphics = Graphics.FromImage(canvasBitmap);

                zoom = 1.0f;
                trbZoom.Value = 10;

                PicCanvas.Width = canvasBitmap.Width;
                PicCanvas.Height = canvasBitmap.Height;

                PicCanvas.Invalidate();
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "PNG (*.png)|*.png|JPG (*.jpg)|*.jpg|BMP (*.bmp)|*.bmp";
            sfd.FileName = "image.png";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(sfd.FileName).ToLower();

                ImageFormat format = ImageFormat.Png;

                if (ext == ".jpg") format = ImageFormat.Jpeg;
                else if (ext == ".bmp") format = ImageFormat.Bmp;

                canvasBitmap.Save(sfd.FileName, format);
            }
        }
    }
}