// <copyright file="DocumentFlowAnchorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// The document the flow was asked for.
/// </summary>
/// <param name="Type">The type of the document (see <see cref="DocumentFlowTypes"/>).</param>
/// <param name="Id">The document.</param>
public sealed record DocumentFlowAnchorDto(string Type, Guid Id);
