#region Header

// QrCodeData.cs: Provides QR code generator that is independent from interface.
// Copyright© 2021 ArdeshirV@protonmail.com, Licensed under LGPLv3+

using System;
using System.IO;
using System.Drawing;
using ArdeshirV.Forms;
using System.Drawing.Imaging;
using ArdeshirV.Tools.QrCode;
using System.Drawing.Drawing2D;

#endregion Header
//---------------------------------------------------------------------------------------
namespace ArdeshirV.Applications.QrCodeGeneratorWithLogo
{
    #region Enumerations
    internal enum ShadowShape
    {
        Circle = 0, Square = 1
    }
    #endregion
    //-----------------------------------------------------------------------------------
    internal class QrCodeData
    {
        #region Variables

        private int intScale;
        private int intBorder;
        private Size sizeImage;
        private string stringText;
        private bool boolEnabledLogo;
        private bool boolDefaultLogo;
        private bool boolAliveLayout;
        private bool boolEnabledShadow;
        private Color colorShadowColor;
        private ShadowShape shadowShape;
        private string stringDefaultLogo;
        private int intShadowBlendPercent;
        private string stringCustomLogoPath;
        private QrCode qrCode;
        private string qrCodeText;
        private Bitmap qrBitmap;
        private string qrBitmapText;
        private int qrBitmapScale;

        #endregion
        //-------------------------------------------------------------------------------
        #region Events

        public delegate void UpdateImage(Image qr);
        public event UpdateImage UpdateImageTrigger;

        #endregion
        //-------------------------------------------------------------------------------
        #region Constructor
        public QrCodeData(Size sizeCanvas)
        {
            InitData();
            sizeImage = sizeCanvas;
        }
        #endregion
        //-------------------------------------------------------------------------------
        #region Utility Methods
        private void InitData()
        {
            intScale = 4;
            intBorder = 1;
            boolAliveLayout = true;
            boolDefaultLogo = true;
            boolEnabledLogo = true;
            boolEnabledShadow = true;
            stringText = string.Empty;
            intShadowBlendPercent = 80;
            stringDefaultLogo = "Bitcoin";
            colorShadowColor = Color.White;
            sizeImage = new Size(100, 100);
            shadowShape = ShadowShape.Circle;
            stringCustomLogoPath = string.Empty;
        }
        //-------------------------------------------------------------------------------
        public void Update()
        {
            if(!boolAliveLayout)
                return;
            UpdateImage handler = UpdateImageTrigger;
            if(handler != null)
                handler(Image);
        }
        //-------------------------------------------------------------------------------
        public void SuspendLayout()
        {
            boolAliveLayout = false;
        }
        //-------------------------------------------------------------------------------
        public void ResumeLayout()
        {
            boolAliveLayout = true;
            Update();
        }
        //-------------------------------------------------------------------------------
        public void SaveImage(string stringFileName)
        {
            Size sizeBack = sizeImage;
            int intScaleBack = intScale;

            try {
                intScale = 9;
                QrCode qr = GetQrCode();
                int intImageSize = qr.Size * intScale;
                sizeImage = new Size(intImageSize, intImageSize);
                using(Image image = DrawQrCode(qr))
                    image.Save(stringFileName, ImageFormat.Png);
            } finally {
                sizeImage = sizeBack;
                intScale = intScaleBack;
            }
        }
        //-------------------------------------------------------------------------------
        private QrCode GetQrCode()
        {
            if(qrCode != null && qrCodeText == stringText)
                return qrCode;
            try {
                qrCode = QrCode.EncodeText(stringText, QrCode.Ecc.High);
                qrCodeText = stringText;
                return qrCode;
            } catch {
                throw new ApplicationException("The input text is too long.");
            }
        }
        //-------------------------------------------------------------------------------
        private Bitmap GetQrBitmap(QrCode qr)
        {
            if(qrBitmap != null && qrBitmapText == stringText &&
               qrBitmapScale == intScale)
                return qrBitmap;
            if(qrBitmap != null)
                qrBitmap.Dispose();
            qrBitmap = qr.ToBitmap(intScale, intBorder);
            qrBitmapText = stringText;
            qrBitmapScale = intScale;
            return qrBitmap;
        }
        //-------------------------------------------------------------------------------
        private Image DrawQrCode(QrCode qr)
        {
            if(qr == null) return null;
            Bitmap code = GetQrBitmap(qr);
            var canvas = new Bitmap(sizeImage.Width, sizeImage.Height);
            try {
                using(Graphics g = Graphics.FromImage(canvas)) {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawImage(code, 0, 0, sizeImage.Width, sizeImage.Height);

                    if(boolEnabledLogo) {
                        int x = sizeImage.Width / 3;
                        int y = sizeImage.Height / 3;
                        int side = Math.Min(x, y);

                        if(boolEnabledShadow) {
                            int alpha = intShadowBlendPercent * 255 / 100;
                            using(Brush brush = new SolidBrush(
                                Color.FromArgb(alpha, colorShadowColor))) {
                                switch(shadowShape) {
                                    case ShadowShape.Circle:
                                        g.FillEllipse(brush, x, y, side, side);
                                        break;
                                    case ShadowShape.Square:
                                        g.FillRectangle(brush, x, y, side, side);
                                        break;
                                    default:
                                        throw new Exception(string.Format(
                                            "Drawing the \"{0}\" is not implemented in QrCodeData.DrawQrCode",
                                            shadowShape.ToString()));
                                }
                            }
                        }

                        if(boolDefaultLogo) {
                            try {
                                Image logo = GlobalResouces.CurrencyLogos.
                                    GetItemByName(stringDefaultLogo);
                                g.DrawImage(logo, x, y, side, side);
                            } catch(Exception exp) {
                                throw new FileLoadException(string.Format(
                                    "\"{0}\" not found in GlobalResouces.CurrencyLogos.Items",
                                    stringDefaultLogo), exp);
                            }
                        } else if(stringCustomLogoPath.Length > 0) {
                            if(!File.Exists(stringCustomLogoPath))
                                throw new FileNotFoundException(string.Format(
                                    "The image file \"{0}\" not found.",
                                    stringCustomLogoPath));
                            using(Stream stream = File.OpenRead(stringCustomLogoPath))
                            using(Image logo = Image.FromStream(stream))
                                g.DrawImage(logo, x, y, side, side);
                        }
                    }
                }
                return canvas;
            } catch {
                canvas.Dispose();
                throw;
            }
        }
        #endregion
        //-------------------------------------------------------------------------------
        #region Properties
        public Image Image
        {
            get {
                return DrawQrCode(GetQrCode());
            }
        }
        //-------------------------------------------------------------------------------
        public string Text
        {
            set {
                if(stringText == value) return;
                stringText = value;
                Update();
            }
            get {
                return stringText;
            }
        }
        //-------------------------------------------------------------------------------
        public bool DefaultLogoEnabled
        {
            set {
                if(boolDefaultLogo == value) return;
                boolDefaultLogo = value;
                Update();
            }
            get {
                return boolDefaultLogo;
            }
        }
        //-------------------------------------------------------------------------------
        public bool EnabledLogo
        {
            set {
                if(boolEnabledLogo == value) return;
                boolEnabledLogo = value;
                Update();
            }
            get {
                return boolEnabledLogo;
            }
        }
        //-------------------------------------------------------------------------------
        public string CustomLogo
        {
            set {
                if(stringCustomLogoPath == value) return;
                stringCustomLogoPath = value ?? string.Empty;
                Update();
            }
            get {
                return stringCustomLogoPath;
            }
        }
        //-------------------------------------------------------------------------------
        public Color ShadowColor
        {
            set {
                if(colorShadowColor == value) return;
                colorShadowColor = value;
                Update();
            }
            get {
                return colorShadowColor;
            }
        }
        //-------------------------------------------------------------------------------
        public int ShadowBlendPercent
        {
            set {
                if(intShadowBlendPercent == value) return;
                intShadowBlendPercent = value;
                Update();
            }
            get {
                return intShadowBlendPercent;
            }
        }
        //-------------------------------------------------------------------------------
        public ShadowShape ShadowShape
        {
            set {
                if(shadowShape == value) return;
                shadowShape = value;
                Update();
            }
            get {
                return shadowShape;
            }
        }
        //-------------------------------------------------------------------------------
        public bool EnabledShadow
        {
            set {
                if(boolEnabledShadow == value) return;
                boolEnabledShadow = value;
                Update();
            }
            get {
                return boolEnabledShadow;
            }
        }
        //-------------------------------------------------------------------------------
        public Size OutputSize
        {
            get {
                return sizeImage;
            }
            set {
                if(sizeImage == value) return;
                sizeImage = value;
                Update();
            }
        }
        //-------------------------------------------------------------------------------
        public string DefaultLogo
        {
            set {
                if(!GlobalResouces.CurrencyLogos.Contains(value))
                    throw new Exception(string.Format(
                        "The \"{0}\" not found in GlobalResouces.CurrencyLogos. " +
                        "Error happened in QrCodeData.DefaultLogo.set.", value));
                if(stringDefaultLogo == value) return;
                stringDefaultLogo = value;
                Update();
            }
            get {
                return stringDefaultLogo;
            }
        }
        #endregion
    }
}
