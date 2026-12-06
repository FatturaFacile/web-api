// <copyright file="FatturaPaSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The attributes of a generated FatturaPA document.
/// </summary>
public sealed record FatturaPaSpec
{
    public string RecipientVat { get; init; } = string.Empty;

    public string Number { get; init; } = "FT-1";

    public string Date { get; init; } = "2026-03-05";

    public string DocumentType { get; init; } = "TD01";

    public decimal Net { get; init; } = 100m;

    public decimal TaxRate { get; init; } = 22m;

    public string SupplierVat { get; init; } = FatturaPaTestXml.SupplierVat;

    public string SupplierName { get; init; } = "Fornitore Srl";

    public bool Withholding { get; init; }

    public bool Competence { get; init; }

    public string? RecipientFiscalCode { get; init; }
}
