// <copyright file="GetAssistantCatalogueQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Dtos;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Query to list the assistant catalogue entries permitted for the caller's role.
/// </summary>
public sealed record GetAssistantCatalogueQuery : IRequest<IReadOnlyList<AssistantCatalogueEntryDto>>;
