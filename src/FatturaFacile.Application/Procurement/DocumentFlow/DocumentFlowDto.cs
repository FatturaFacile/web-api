// <copyright file="DocumentFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// The chain of documents around one document, from the requisition to the credit note (Laravel "DocumentFlowService::flow").
/// </summary>
/// <param name="Anchor">The document the flow was asked for.</param>
/// <param name="Nodes">The documents.</param>
/// <param name="Edges">The links between the documents.</param>
/// <param name="Quantities">The quantities of all the orders.</param>
/// <param name="Orders">The quantities of each order.</param>
public sealed record DocumentFlowDto(
    DocumentFlowAnchorDto Anchor,
    IReadOnlyList<DocumentFlowNodeDto> Nodes,
    IReadOnlyList<DocumentFlowEdgeDto> Edges,
    DocumentFlowQuantitiesDto Quantities,
    IReadOnlyList<DocumentFlowOrderDto> Orders);
