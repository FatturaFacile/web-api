// <copyright file="ConversionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The outcome of a conversion: the document created, the traceability links and the requisitions it touched.
/// </summary>
/// <param name="TargetType">The target ("rfq" or "po").</param>
/// <param name="TargetDocumentId">The document created.</param>
/// <param name="TargetDocumentNumber">The number of the document.</param>
/// <param name="Links">One link per converted requisition line.</param>
/// <param name="Requisitions">The requisitions after the conversion.</param>
public sealed record ConversionResult(
    string TargetType,
    Guid TargetDocumentId,
    string TargetDocumentNumber,
    IReadOnlyList<RequisitionDocumentLinkDto> Links,
    IReadOnlyList<ConvertedRequisitionDto> Requisitions);
