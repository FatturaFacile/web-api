// <copyright file="ConsignmentForceInvoiceResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The outcome of the immediate invoicing of a lot.
/// </summary>
/// <param name="GeneratedDocumentType">The kind of document.</param>
/// <param name="GeneratedDocumentId">The document.</param>
/// <param name="Lot">The lot.</param>
public sealed record ConsignmentForceInvoiceResultDto(string? GeneratedDocumentType, Guid? GeneratedDocumentId, ConsignmentLotDto Lot);
