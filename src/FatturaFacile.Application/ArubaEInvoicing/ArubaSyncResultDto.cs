// <copyright file="ArubaSyncResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of the alignment with Aruba.</summary>
/// <param name="Created">The received invoices that were copied to the company.</param>
/// <param name="Updated">The issued invoices whose state changed.</param>
/// <param name="Notifications">The notifications that were new.</param>
public sealed record ArubaSyncResultDto(int Created, int Updated, int Notifications);
