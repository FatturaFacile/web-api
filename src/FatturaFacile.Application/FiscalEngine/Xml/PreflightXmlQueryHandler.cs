// <copyright file="PreflightXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// Runs the preflight pipeline.
/// </summary>
/// <param name="pipeline">The pipeline.</param>
public sealed class PreflightXmlQueryHandler(XmlPreflightPipeline pipeline) : IRequestHandler<PreflightXmlQuery, XmlPreflightReportDto>
{
    /// <inheritdoc/>
    public Task<XmlPreflightReportDto> Handle(PreflightXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var xml = request.Xml!;
        var schema = (string.IsNullOrEmpty(request.Schema) ? XmlPreflightPipeline.Detect(xml) : request.Schema)
            ?? throw new BusinessRuleViolationException(
                FiscalEngineErrors.XmlSchemaUndetected,
                "The schema of the document could not be recognised: pass the schema identifier.");
        return Task.FromResult(pipeline.Check(schema, xml));
    }
}
