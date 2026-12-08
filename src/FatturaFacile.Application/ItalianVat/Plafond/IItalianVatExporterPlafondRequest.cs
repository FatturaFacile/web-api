// <copyright file="IItalianVatExporterPlafondRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The parameters shared by the read and the evaluation of the exporter plafond.
/// </summary>
public interface IItalianVatExporterPlafondRequest
{
    /// <summary>Gets the reference mode.</summary>
    public string? Mode { get; }

    /// <summary>Gets the date of the check.</summary>
    public DateOnly? AsOf { get; }
}
