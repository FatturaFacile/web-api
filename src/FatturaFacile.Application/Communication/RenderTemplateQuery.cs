// <copyright file="RenderTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Fills in a saved template with the given variables; every placeholder needs one.</summary>
/// <param name="Id">The template.</param>
/// <param name="Variables">The variables.</param>
public sealed record RenderTemplateQuery(Guid Id, IReadOnlyDictionary<string, JsonElement>? Variables) : IRequest<RenderedTemplateDto>;
