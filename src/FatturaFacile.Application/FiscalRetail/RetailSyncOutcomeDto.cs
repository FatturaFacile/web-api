// <copyright file="RetailSyncOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>What happened to one offline sale.</summary>
/// <param name="ClientUuid">The key of the till.</param>
/// <param name="Status">created, duplicate or conflict.</param>
/// <param name="SaleId">The sale.</param>
/// <param name="ReceiptNumber">The receipt number given by the server.</param>
/// <param name="ConflictId">The conflict.</param>
/// <param name="Reason">Why the sale was not taken in.</param>
public sealed record RetailSyncOutcomeDto(Guid ClientUuid, string Status, Guid? SaleId = null, string? ReceiptNumber = null, Guid? ConflictId = null, string? Reason = null);
