// <copyright file="ToolLetterPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Application.Tools.VcardQr;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Prints a letter on A4 for a window envelope.</summary>
internal static class ToolLetterPdf
{
    private const double RightWindow = 118d;
    private const double TextTop = 95d;
    private const double ContinuationTop = 20d;
    private const double TextBottom = 275d;
    private const double Step = 5d;
    private const double Size = 10.5d;
    private const double ParagraphGap = 3d;

    /// <summary>The room the closing, the signature and the name need together.</summary>
    private const double ClosingHeight = 30d;

    /// <summary>Prints the letter.</summary>
    /// <param name="input">What was entered; it has no issues.</param>
    /// <param name="print">The content to print.</param>
    /// <param name="labels">The words in the language of the letter.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(LetterInput input, LetterPrint print, LetterLabels labels)
    {
        var page = new ToolPageWriter();
        var logo = VcardLogo.TryParse(input.Logo, out var found) ? found : null;
        page.Header(print.Sender.Name, [.. SwissQrBillSvgRenderer.AddressLines(print.Sender).Skip(1), print.Contact], logo);
        page.Window(string.Equals(input.Window, LetterWindows.Left, StringComparison.Ordinal) ? ToolPageWriter.Left : RightWindow, print.Recipient);

        var date = labels.Day(input.Date!.Value, input.Language);
        page.Text(ToolPageWriter.Left, TextTop, Size, print.Place.Length > 0 ? $"{print.Place}, {date}" : date);
        var y = TextTop + 12;
        if (print.Subject.Length > 0)
        {
            y = Paragraph(page, y, print.Subject, 11, bold: true) + 1;
        }

        if (print.Salutation.Length > 0)
        {
            y = Paragraph(page, y, print.Salutation) + ParagraphGap;
        }

        y = Body(page, y, print.Body);
        Signature(page, y + Step, print);
        page.PageNumbers((number, count) => labels.Page
            .Replace(":pages", count.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace(":page", number.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal));
        return page.Canvas.ToPdf();
    }

    private static double Body(ToolPageWriter page, double y, IReadOnlyList<string> lines)
    {
        var gap = false;
        foreach (var line in lines)
        {
            if (line.Length == 0)
            {
                gap = true;
                continue;
            }

            // Several empty lines separate paragraphs like one.
            y += gap ? ParagraphGap : 0;
            gap = false;
            y = Paragraph(page, y, line);
        }

        return y;
    }

    private static double Paragraph(ToolPageWriter page, double y, string text, double size = Size, bool bold = false)
    {
        foreach (var line in ToolPageWriter.Wrap(text, ToolPageWriter.Right - ToolPageWriter.Left, size, bold))
        {
            y = Room(page, y, Step);
            page.Text(ToolPageWriter.Left, y, size, line, bold);
            y += Step;
        }

        return y;
    }

    private static void Signature(ToolPageWriter page, double y, LetterPrint print)
    {
        y = Room(page, y, ClosingHeight);
        if (print.Closing.Length > 0)
        {
            page.Text(ToolPageWriter.Left, y, Size, print.Closing);
        }

        // Room for the handwritten signature.
        y += 19;
        var name = print.Signature.Length > 0 ? print.Signature : print.Sender.Name;
        page.Text(ToolPageWriter.Left, y, Size, name);
        if (!string.Equals(name, print.Sender.Name, StringComparison.Ordinal))
        {
            page.Text(ToolPageWriter.Left, y + Step, Size, print.Sender.Name);
        }
    }

    private static double Room(ToolPageWriter page, double y, double height)
    {
        if (y + height <= TextBottom)
        {
            return y;
        }

        page.Canvas.NewPage();
        return ContinuationTop;
    }
}
