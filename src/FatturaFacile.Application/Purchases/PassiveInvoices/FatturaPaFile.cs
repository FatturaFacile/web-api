// <copyright file="FatturaPaFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// A received FatturaPA file read into plain values: the seller, the addressee and one entry per document.
/// </summary>
/// <param name="Supplier">The seller.</param>
/// <param name="RecipientVat">The VAT number of the addressee, or <see langword="null"/>.</param>
/// <param name="RecipientFiscalCode">The fiscal code of the addressee, or <see langword="null"/>.</param>
/// <param name="Documents">The documents of the file (at least one).</param>
public sealed record FatturaPaFile(FatturaPaParty Supplier, string? RecipientVat, string? RecipientFiscalCode, IReadOnlyList<FatturaPaDocument> Documents);
