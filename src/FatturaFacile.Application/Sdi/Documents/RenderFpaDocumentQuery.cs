// <copyright file="RenderFpaDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Renders the file of an envelope as HTML.
/// </summary>
/// <param name="Id">The envelope.</param>
/// <param name="Style">"ministerial" (default) or "assosoftware".</param>
public sealed record RenderFpaDocumentQuery(Guid Id, string? Style) : IRequest<string>;
