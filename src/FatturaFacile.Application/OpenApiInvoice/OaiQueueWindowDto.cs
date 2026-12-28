// <copyright file="OaiQueueWindowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The daily window in which the Italian tax agency queues receipts.</summary>
/// <param name="Active">Whether it is open now.</param>
/// <param name="Timezone">The time zone.</param>
/// <param name="From">The start.</param>
/// <param name="To">The end.</param>
public sealed record OaiQueueWindowDto(bool Active, string Timezone, string From, string To);
