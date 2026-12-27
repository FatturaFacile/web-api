// <copyright file="OaiSupplierSimulationBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>A simulated supplier invoice.</summary>
/// <param name="FiscalId">The receiving fiscal identifier.</param>
/// <param name="Invoice">The optional FatturaPA XML.</param>
public sealed record OaiSupplierSimulationBody(string? FiscalId, string? Invoice);
