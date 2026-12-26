// <copyright file="OaiCashierBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of a new cashier.</summary>
/// <param name="Email">The e-mail.</param>
/// <param name="Name">The name.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
public sealed record OaiCashierBody(string? Email, string? Name, string? FiscalId);
