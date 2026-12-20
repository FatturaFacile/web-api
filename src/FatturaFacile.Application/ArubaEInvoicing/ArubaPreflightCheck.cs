// <copyright file="ArubaPreflightCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of the checks of an invoice file.</summary>
/// <param name="Problems">What is wrong with the file; empty when it passed.</param>
/// <param name="File">The invoice read from the file, when it could be read.</param>
public sealed record ArubaPreflightCheck(IReadOnlyList<string> Problems, FatturaPaFile? File);
