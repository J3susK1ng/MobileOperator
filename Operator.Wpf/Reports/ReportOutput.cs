using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Xml;
using Microsoft.Win32;
using Operator.Interfaces.DTO;

namespace Operator.Wpf.Reports
{
    internal sealed class ReportOutput : IReportOutput
    {
        public bool Print(Statement report)
        {
            var dialog = new PrintDialog();
            if (dialog.ShowDialog() != true) return false;
            var doc = new FlowDocument
            {
                PageWidth = dialog.PrintableAreaWidth,
                PageHeight = dialog.PrintableAreaHeight,
                PagePadding = new Thickness(34),
                ColumnWidth = dialog.PrintableAreaWidth,
                FontSize = 12
            };
            doc.Blocks.Add(new Paragraph(new Bold(new Run("Детализация звонков · МСК"))) { FontSize = 18 });
            doc.Blocks.Add(new Paragraph(new Run(report.Title)));
            foreach (var x in report.Rows)
            {
                var p = new Paragraph { KeepTogether = true, Margin = new Thickness(0, 0, 0, 10) };
                p.Inlines.Add(new Bold(new Run(x.At.ToString("dd.MM.yyyy HH:mm:ss") + "   " + x.Direction)));
                p.Inlines.Add(new LineBreak());
                p.Inlines.Add(new Run(x.From + " → " + x.To + "   " + x.Kind + "   " + x.Minutes +
                    " мин   " + x.Charged.ToString("N2") + " ₽"));
                doc.Blocks.Add(p);
            }
            doc.Blocks.Add(new Paragraph(new Bold(new Run(report.Summary))));
            dialog.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Детализация");
            return true;
        }

        public bool Export(Statement report)
        {
            var save = new SaveFileDialog
            {
                Filter = "Книга Excel|*.xlsx",
                DefaultExt = ".xlsx",
                FileName = "Звонки_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"),
                OverwritePrompt = true
            };
            if (save.ShowDialog() != true) return false;
            string path = save.FileName;
            string temp = Path.Combine(Path.GetDirectoryName(path), Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
                using (var zip = new ZipArchive(file, ZipArchiveMode.Create))
                    Write(zip, report);
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
                return true;
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        private const string Sheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string Rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        private static void Part(ZipArchive zip, string name, string text)
        {
            using (var w = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false)))
                w.Write(text);
        }

        private static void Write(ZipArchive zip, Statement report)
        {
            Part(zip, "[Content_Types].xml",
                "<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'>" +
                "<Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/>" +
                "<Default Extension='xml' ContentType='application/xml'/>" +
                "<Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/>" +
                "<Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
            const string begin = "<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'>" +
                "<Relationship Id='rId1' Type='" + Rel + "/";
            Part(zip, "_rels/.rels", begin + "officeDocument' Target='xl/workbook.xml'/></Relationships>");
            Part(zip, "xl/_rels/workbook.xml.rels", begin + "worksheet' Target='worksheets/sheet1.xml'/></Relationships>");
            Part(zip, "xl/workbook.xml", "<workbook xmlns='" + Sheet + "' xmlns:r='" + Rel + "'>" +
                "<sheets><sheet name='Звонки' sheetId='1' r:id='rId1'/></sheets></workbook>");
            using (var stream = zip.CreateEntry("xl/worksheets/sheet1.xml").Open())
            using (var w = XmlWriter.Create(stream))
            {
                w.WriteStartElement("worksheet", Sheet);
                w.WriteStartElement("cols", Sheet);
                w.WriteStartElement("col", Sheet);
                w.WriteAttributeString("min", "1"); w.WriteAttributeString("max", "7");
                w.WriteAttributeString("width", "23"); w.WriteAttributeString("customWidth", "1");
                w.WriteEndElement(); w.WriteEndElement();
                w.WriteStartElement("sheetData", Sheet);
                int n = 1;
                Row(w, n++, report.Title);
                Row(w, n++, "Дата и время (МСК)", "Откуда", "Куда", "Направление", "Тип", "Минуты", "Списано, ₽");
                foreach (var x in report.Rows)
                    Row(w, n++, x.At.ToString("dd.MM.yyyy HH:mm:ss"), x.From, x.To,
                        x.Direction, x.Kind, x.Minutes, x.Charged);
                Row(w, n, "Звонков " + report.Rows.Count, "", "", "", "Всего", report.Minutes, report.Total);
                w.WriteEndElement();
                w.WriteStartElement("mergeCells", Sheet);
                w.WriteStartElement("mergeCell", Sheet); w.WriteAttributeString("ref", "A1:G1");
                w.WriteEndElement(); w.WriteEndElement(); w.WriteEndElement();
            }
        }

        private static void Row(XmlWriter w, int index, params object[] values)
        {
            w.WriteStartElement("row", Sheet);
            w.WriteAttributeString("r", index.ToString(CultureInfo.InvariantCulture));
            for (int i = 0; i < values.Length; i++)
            {
                w.WriteStartElement("c", Sheet);
                w.WriteAttributeString("r", ((char)('A' + i)).ToString() + index);
                if (values[i] is string)
                {
                    w.WriteAttributeString("t", "inlineStr");
                    w.WriteStartElement("is", Sheet);
                    w.WriteElementString("t", Sheet, (string)values[i]);
                    w.WriteEndElement();
                }
                else w.WriteElementString("v", Sheet, Convert.ToString(values[i], CultureInfo.InvariantCulture));
                w.WriteEndElement();
            }
            w.WriteEndElement();
        }
    }
}
