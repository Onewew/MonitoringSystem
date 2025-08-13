using System;
using System.Collections.Generic;
using System.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace MonitoringSystem.Classes
{
    public static class CreatePDF
    {
        public static void CreatePDFs(string Number, string Date, string Equipment, string Time, string Materials, string Price, string Force)
        {
            PdfDocument document = new PdfDocument();
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont font = new XFont("Verdana", 16, XFontStyle.Bold);
            XFont font2 = new XFont("Verdana", 14, XFontStyle.Regular);
            gfx.DrawString("Отчёт о работе Станка", font, XBrushes.Black,
                new XRect(0, 50, page.Width, page.Height), XStringFormats.TopCenter);
            gfx.DrawString($"Станок {Number}", font2, XBrushes.Black,
                new XRect(20, 90, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Нагрузка: {Date}", font2, XBrushes.Black,
                new XRect(20, 115, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Статус: {Equipment}", font2, XBrushes.Black,
                new XRect(20, 140, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Время работы: {Time}", font2, XBrushes.Black,
                new XRect(20, 165, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Название шпинделя: {Materials}", font2, XBrushes.Black,
                new XRect(20, 190, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Скорость шпинделя: {Price}", font2, XBrushes.Black,
                new XRect(20, 215, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString($"Название программы: {Price}", font2, XBrushes.Black,
                new XRect(20, 240, page.Width, page.Height), XStringFormats.TopLeft);
            string filename = $"Report[{Number}].pdf";
            document.Save(filename);
            Process.Start(filename);
        }
    }
}
