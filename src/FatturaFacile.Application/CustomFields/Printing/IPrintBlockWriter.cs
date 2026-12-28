// <copyright file="IPrintBlockWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Writes the parts of the blocks of a template in one output format. Every text is plain, not markup.</summary>
public interface IPrintBlockWriter
{
    /// <summary>Starts a block.</summary>
    /// <param name="type">The block type.</param>
    /// <param name="id">The block identifier.</param>
    /// <param name="style">The style object of the block.</param>
    public void Begin(string type, string id, JsonElement style);

    /// <summary>Ends the block; a block without content leaves nothing.</summary>
    public void End();

    /// <summary>Writes the company header.</summary>
    /// <param name="logo">The logo, when it is shown.</param>
    /// <param name="logoHeight">The height of the logo in millimetres.</param>
    /// <param name="name">The company name.</param>
    /// <param name="lines">The address and contact lines.</param>
    public void Header(PrintImage? logo, double logoHeight, string name, IReadOnlyList<string> lines);

    /// <summary>Writes a titled frame.</summary>
    /// <param name="title">The title.</param>
    /// <param name="lines">The lines; the first one stands out.</param>
    public void Box(string title, IReadOnlyList<string> lines);

    /// <summary>Writes label and value rows.</summary>
    /// <param name="title">The title, if any.</param>
    /// <param name="items">The rows.</param>
    public void Rows(string? title, IReadOnlyList<PrintRow> items);

    /// <summary>Writes a table.</summary>
    /// <param name="title">The title, if any.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="rows">The cells by row.</param>
    /// <param name="footer">The closing total, if any.</param>
    /// <param name="zebra">Whether every other row is shaded.</param>
    public void Table(string? title, IReadOnlyList<PrintColumn> columns, IReadOnlyList<IReadOnlyList<string>> rows, PrintRow? footer, bool zebra);

    /// <summary>Writes a rule.</summary>
    /// <param name="thickness">The thickness in pixels.</param>
    public void Divider(double thickness);

    /// <summary>Leaves a space.</summary>
    /// <param name="millimetres">The height.</param>
    public void Spacer(double millimetres);

    /// <summary>Writes a free text.</summary>
    /// <param name="html">The fragment, already sanitised.</param>
    public void RichText(string html);

    /// <summary>Writes the footer.</summary>
    /// <param name="text">The plain text.</param>
    /// <param name="html">The free fragment, already sanitised.</param>
    /// <param name="branding">The footer of the brand.</param>
    /// <param name="pageNumbers">Whether the pages are numbered.</param>
    public void Footer(string text, string html, string branding, bool pageNumbers);

    /// <summary>Writes the Swiss QR-bill payment slip.</summary>
    /// <param name="data">The document, which carries the bill.</param>
    /// <param name="scissors">Whether the perforation line has scissors.</param>
    /// <param name="pageBreak">Whether the slip starts a new page.</param>
    public void QrSlip(PrintDocumentData data, bool scissors, bool pageBreak);
}
