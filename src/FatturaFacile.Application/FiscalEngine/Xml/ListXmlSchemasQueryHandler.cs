// <copyright file="ListXmlSchemasQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Returns the registered schemas.
/// </summary>
/// <param name="pipeline">The pipeline.</param>
public sealed class ListXmlSchemasQueryHandler(XmlPreflightPipeline pipeline)
    : IRequestHandler<ListXmlSchemasQuery, IReadOnlyList<XmlSchemaDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<XmlSchemaDto>> Handle(ListXmlSchemasQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(pipeline.Schemas());
}
