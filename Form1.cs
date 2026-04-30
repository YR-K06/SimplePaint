namespace SimplePaint
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Drawing.Printing;
    using System.Windows.Forms;
    using System.Drawing.Drawing2D;
    public partial class Form1 : Form
    {
        enum ToolType{ Line, Rectangle, Circle }  // 사용할도형타입
        private Bitmap canvasBitmap;          // 실제그림이저장되는비트맵
        private Graphics canvasGraphics;      // 비트맵위에그리기위한객체
        private bool isDrawing= false;       // 현재드래그중인지여부
        private Point startPoint;             // 드래그시작점
        private Point endPoint;               // 드래그끝점
        private ToolType currentTool= ToolType.Line;  // 현재선택된도형
        private Color currentColor= Color.Black;      // 현재색상
        private int currentLineWidth= 2;              // 현재선두께

        public Form1()
        {
            InitializeComponent();
            // 디자이너에서 변경이 적용되지 않을 경우 런타임에서 강제로 굵게 설정
            groupBox1.Font = new Font(groupBox1.Font.FontFamily, groupBox1.Font.Size, FontStyle.Bold);
            // 캔버스초기화
            canvasBitmap= new Bitmap(PicCanvas.Width, PicCanvas.Height);
            canvasGraphics= Graphics.FromImage(canvasBitmap);
            canvasGraphics.Clear(Color.White);   // 캔버스를흰색으로초기화

            // 마우스이벤트연결
            PicCanvas.MouseDown+= PicCanvas_MouseDown;
            PicCanvas.MouseMove+= PicCanvas_MouseMove;
            PicCanvas.MouseUp+= PicCanvas_MouseUp;// picCanvas가다시그려질때PicCanvas_Paint함수를실행하도록연결
            PicCanvas.Paint+= PicCanvas_Paint;// 도형선택버튼이벤트연결

            btnLine.Click+= btnLine_Click;
            btnRectangle.Click+= btnRectangle_Click;
            btnCircle.Click+= btnCircle_Click;

            btnSaveFile.Click += btnSaveFile_Click;

            // 색상콤보박스이벤트연결
            cmbColor.SelectedIndexChanged+= cmbColor_SelectedIndexChanged;
            cmbColor.SelectedIndex= 0;  // 기본값: Black

            // 선두께트랙바이벤트연결
            trbLineWidth.Minimum= 1;    // 최소값
            trbLineWidth.Maximum= 10;   // 최대값
            trbLineWidth.Value= 2;
            trbLineWidth.ValueChanged+= trbLineWidth_ValueChanged;
        }
        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;             // 드래그시작
            startPoint= e.Location;      // 시작점저장
        }
        private void PicCanvas_MouseMove(object sender, MouseEventArgs e){if (!isDrawing) return;       // 그림그리기와상관없는마우스움직임은무시
        endPoint= e.Location;        // 현재위치갱신
            // picCanvas를다시그려라(Paint 이벤트를발생시킨다)
        PicCanvas.Invalidate();       // 화면다시그리기(미리보기)
        }


        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return; 
            // 그림그리기와상관없는마우스움직임은무시
            isDrawing= false;          // 드래그종료
            endPoint= e.Location;

            // 실제비트맵에도형그리기(확정)
            using (Pen pen= new Pen(currentColor, currentLineWidth))
            {
                DrawShape(canvasGraphics, pen, startPoint, endPoint);
            }
            PicCanvas.Invalidate();     // 다시그려서결과반영, Paint 이벤트발생
        }

        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(canvasBitmap, 0, 0);
            if (!isDrawing) return;// 점선펜(미리보기용)
            using (Pen previewPen= new Pen(currentColor, currentLineWidth))
            {
                previewPen.DashStyle= DashStyle.Dash;
                DrawShape(e.Graphics, previewPen, startPoint, endPoint);
            }
        }

        private void DrawShape(Graphics g, Pen pen, Point p1, Point p2)
        {
            Rectangle rect = GetRectangle(p1, p2);
            switch (currentTool) {
                case ToolType.Line:
                    g.DrawLine(pen, p1, p2);
                    break;
                case ToolType.Rectangle:
                    g.DrawRectangle(pen, rect);
                    break;
                case ToolType.Circle
                : g.DrawEllipse(pen, rect);
                    break;
            }
        }

        private Rectangle GetRectangle(Point p1, Point p2) 
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p1.X - p2.X),
                Math.Abs(p1.Y - p2.Y)); 
        }

        private void btnLine_Click(object sender, EventArgs e) { 
            currentTool = ToolType.Line; 
        }
        private void btnRectangle_Click(object sender, EventArgs e) { 
            currentTool = ToolType.Rectangle;
        }
        private void btnCircle_Click(object sender, EventArgs e) {
            currentTool = ToolType.Circle; 
        }

        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbColor.SelectedIndex)
            {
                case 0: // Black 검정
                        currentColor= Color.Black;
                    break;
                case 1: // Red 빨강
                currentColor= Color.Red;break;
                case 2: // Blue 파랑
                currentColor= Color.Blue;
                    break;
                case 3: // Green 녹색
                currentColor= Color.Green;
                    break;
                default:currentColor= Color.Black;
                    break;
            }
        }

        private void trbLineWidth_ValueChanged(object sender, EventArgs e)
        {
            currentLineWidth = trbLineWidth.Value; 
        }
        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "PNG 파일 (*.png)|*.png|JPG 파일 (*.jpg)|*.jpg|BMP 파일 (*.bmp)|*.bmp";
            sfd.Title = "이미지 저장";
            sfd.FileName = "image";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;

                switch (sfd.FilterIndex)
                {
                    case 1:
                        format = ImageFormat.Png;
                        break;
                    case 2:
                        format = ImageFormat.Jpeg;
                        break;
                    case 3:
                        format = ImageFormat.Bmp;
                        break;
                }

                canvasBitmap.Save(sfd.FileName, format);
            }
        }

    }
}
