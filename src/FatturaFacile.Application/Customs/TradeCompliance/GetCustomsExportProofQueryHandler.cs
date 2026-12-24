// <copyright file="GetCustomsExportProofQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Handles <see cref="GetCustomsExportProofQuery"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="assessments">The assessment decisions.</param>
public sealed class GetCustomsExportProofQueryHandler(CustomsDeclarationStore store, ICustomsAssessmentReader assessments)
    : IRequestHandler<GetCustomsExportProofQuery, CustomsExportProofDto>
{
    /// <inheritdoc/>
    public Task<CustomsExportProofDto> Handle(GetCustomsExportProofQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsExportProofDto> HandleCoreAsync(GetCustomsExportProofQuery request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var decision = (await assessments.ListAsync(cancellationToken).ConfigureAwait(false))
            .Where(d => d.DeclarationId == declaration.Id && string.Equals(d.DocumentType, ICustomsAssessmentReader.ExportDocumentType, StringComparison.Ordinal))
            .OrderByDescending(d => d.Version)
            .FirstOrDefault();
        return new CustomsExportProofDto(decision is not null, decision);
    }
}
