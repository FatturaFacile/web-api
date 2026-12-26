// <copyright file="OaiCashRegisterBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of a cash register change.</summary>
/// <param name="Label">The label.</param>
public sealed record OaiCashRegisterBody(string? Label);
