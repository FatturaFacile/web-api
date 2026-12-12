// <copyright file="RibaCreditor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// The creditor of a Ri.Ba. file: the company and the account the receipts are credited to.
/// </summary>
/// <param name="Name">The name of the company.</param>
/// <param name="TaxCode">The VAT number or fiscal code of the company, without the "IT" prefix.</param>
/// <param name="Bank">The ABI, CAB and account of the bank.</param>
public sealed record RibaCreditor(string Name, string TaxCode, RibaBankCoordinates Bank);
