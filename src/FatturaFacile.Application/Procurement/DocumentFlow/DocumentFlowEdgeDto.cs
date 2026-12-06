// <copyright file="DocumentFlowEdgeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// A link between two documents of the flow.
/// </summary>
/// <param name="From">The key of the source node ("type:id").</param>
/// <param name="To">The key of the target node ("type:id").</param>
/// <param name="Relation">The relation: sourced_by, awarded_to, converted_to, called_off_by, received_by, matched_by, invoiced_by, returned_by or credited_by.</param>
public sealed record DocumentFlowEdgeDto(string From, string To, string Relation);
