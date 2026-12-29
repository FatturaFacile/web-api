// <copyright file="ExportProcessingRegisterCsvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="ExportProcessingRegisterCsvQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="documents">The documents.</param>
public sealed class ExportProcessingRegisterCsvQueryHandler(
    AssociationCapabilityGate gate,
    PrivacyDocuments documents)
    : IRequestHandler<ExportProcessingRegisterCsvQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(ExportProcessingRegisterCsvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var register = await documents.RegisterAsync(cancellationToken).ConfigureAwait(false);
        var content = CsvDocument.ToBytes([register.Headers, .. register.Rows]);
        return new AssociationFileDto(content, "text/csv; charset=UTF-8", "processing-register.csv");
    }
}
