// <copyright file="GetRegistryImportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Shows an import with its rows.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="batches">The imports.</param>
/// <param name="protector">The protector of personal data.</param>
public sealed class GetRegistryImportQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationImportBatch> batches,
    ISecretProtector protector)
    : IRequestHandler<GetRegistryImportQuery, RegistryImportDto>
{
    /// <inheritdoc/>
    public Task<RegistryImportDto> Handle(GetRegistryImportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegistryImportDto> HandleCoreAsync(GetRegistryImportQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var batch = await batches.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Import not found.");
        return new RegistryImportDto(batch.Id, batch.Status, RegistryImportMapping.Summary(batch), RegistryImportMapping.Rows(batch, protector));
    }
}
