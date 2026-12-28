// <copyright file="GetToolDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools;

/// <summary>Reads a draft of the current user.</summary>
/// <param name="Tool">The tool.</param>
/// <param name="Id">The identifier.</param>
public sealed record GetToolDocumentQuery(string Tool, Guid Id) : IRequest<ToolDocumentDto>;
