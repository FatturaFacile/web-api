// <copyright file="ListTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the templates.</summary>
/// <param name="Grid">The grid part.</param>
/// <param name="Code">Only of this code.</param>
/// <param name="Channel">Only of this channel.</param>
/// <param name="Locale">Only in this language.</param>
public sealed record ListTemplatesQuery(GridRequest Grid, string? Code, string? Channel, string? Locale) : IRequest<GridResult<CommunicationTemplateDto>>;
