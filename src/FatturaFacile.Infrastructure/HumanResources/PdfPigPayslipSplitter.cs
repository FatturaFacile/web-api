// <copyright file="PdfPigPayslipSplitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Payslips;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using UglyToad.PdfPig.Writer;

namespace FatturaFacile.Infrastructure.HumanResources;

/// <summary>Reads and splits payroll PDFs with PdfPig.</summary>
public sealed class PdfPigPayslipSplitter : IPayslipPdfSplitter
{
    /// <inheritdoc/>
    public IReadOnlyList<string>? ReadPageTexts(ReadOnlyMemory<byte> content)
    {
        try
        {
            using var document = PdfDocument.Open(content.ToArray());
            return [.. Enumerable.Range(1, document.NumberOfPages).Select(x => ContentOrderTextExtractor.GetText(document.GetPage(x)))];
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            // A damaged or encrypted upload fails in many ways; all of them mean the file cannot be read.
            return null;
        }
    }

    /// <inheritdoc/>
    public byte[] ExtractPages(ReadOnlyMemory<byte> content, IReadOnlyList<int> pageNumbers)
    {
        ArgumentNullException.ThrowIfNull(pageNumbers);
        using var source = PdfDocument.Open(content.ToArray());
        using var builder = new PdfDocumentBuilder();
        foreach (var number in pageNumbers)
        {
            _ = builder.AddPage(source, number);
        }

        return builder.Build();
    }
}
