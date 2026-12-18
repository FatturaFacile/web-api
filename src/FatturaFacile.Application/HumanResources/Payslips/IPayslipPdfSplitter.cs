// <copyright file="IPayslipPdfSplitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Reads and splits the PDF files of the payroll.</summary>
public interface IPayslipPdfSplitter
{
    /// <summary>Reads the text of every page.</summary>
    /// <param name="content">The PDF.</param>
    /// <returns>The texts in page order, or <see langword="null"/> when the file cannot be read.</returns>
    public IReadOnlyList<string>? ReadPageTexts(ReadOnlyMemory<byte> content);

    /// <summary>Builds a PDF with some pages of another one.</summary>
    /// <param name="content">The source PDF, already read once.</param>
    /// <param name="pageNumbers">The pages, counted from 1.</param>
    /// <returns>The new PDF.</returns>
    public byte[] ExtractPages(ReadOnlyMemory<byte> content, IReadOnlyList<int> pageNumbers);
}
