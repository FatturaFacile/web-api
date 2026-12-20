// <copyright file="PreservationItemDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The details a preserved document is searched by.</summary>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="CounterpartName">The name of the counterpart.</param>
/// <param name="CounterpartVatNumber">The VAT number of the counterpart.</param>
public sealed record PreservationItemDetails(DateOnly? DocumentDate, string? DocumentNumber, string? CounterpartName, string? CounterpartVatNumber);
