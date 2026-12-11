// <copyright file="CompareContractVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Handles <see cref="CompareContractVersionsQuery"/>: both versions must exist in the contract.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="versions">The document versions.</param>
public sealed class CompareContractVersionsQueryHandler(ContractAuthoringCatalogue catalogue, IRepository<ContractDocumentVersion> versions)
    : IRequestHandler<CompareContractVersionsQuery, ContractVersionDiffDto>
{
    /// <inheritdoc/>
    public Task<ContractVersionDiffDto> Handle(CompareContractVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractVersionDiffDto> HandleCoreAsync(CompareContractVersionsQuery query, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        var older = await FindAsync(query, query.From!.Value, cancellationToken).ConfigureAwait(false);
        var newer = await FindAsync(query, query.To!.Value, cancellationToken).ConfigureAwait(false);
        var lines = ContractTextDiff.Lines(older.Body, newer.Body);
        return new ContractVersionDiffDto(
            older.VersionNo,
            newer.VersionNo,
            lines.Count(l => string.Equals(l.Type, ContractTextDiff.Added, StringComparison.Ordinal)),
            lines.Count(l => string.Equals(l.Type, ContractTextDiff.Removed, StringComparison.Ordinal)),
            lines);
    }

    private async Task<ContractDocumentVersion> FindAsync(CompareContractVersionsQuery query, int number, CancellationToken cancellationToken)
    {
        var kind = query.Kind;
        var contractId = query.ContractId;
        var found = await versions.ListAsync(v => v.ContractKind == kind && v.ContractId == contractId && v.VersionNo == number, cancellationToken).ConfigureAwait(false);
        return found.FirstOrDefault() ?? throw ContractAuthoringErrors.VersionNotFound();
    }
}
