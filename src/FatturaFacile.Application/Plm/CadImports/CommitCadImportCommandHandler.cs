// <copyright file="CommitCadImportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Commits an import to the manufacturing bill.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="items">The items.</param>
/// <param name="boms">The bills.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="committer">The committer.</param>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CommitCadImportCommandHandler(
    IRepository<CadImportSession> sessions,
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<ItemRevision> revisions,
    CadBomCommitter committer,
    CadImportReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CommitCadImportCommand, CadImportDto>
{
    /// <inheritdoc/>
    public Task<CadImportDto> Handle(CommitCadImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CadImportDto> HandleCoreAsync(CommitCadImportCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.CadImportNotFound();
        if (string.Equals(session.Status, PlmVocabulary.CadCommitted, StringComparison.Ordinal))
        {
            throw PlmErrors.CadAlreadyCommitted();
        }

        var product = (session.ProductId is { } productId ? await items.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false) : null)
            ?? throw PlmErrors.CadNothingToCommit();

        var parts = JsonSerializer.Deserialize<List<CadPart>>(session.ParsedPartListJson, PlmJson.Options) ?? [];
        var codes = parts.Select(p => p.ItemCode).Distinct(StringComparer.Ordinal).ToList();
        var byCode = (await items.ListAsync(i => codes.Contains(i.ItemCode), cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.ItemCode, StringComparer.Ordinal);
        var lines = CadBomCommitter.Lines(product.Id, parts, byCode);
        if (lines.Count == 0)
        {
            throw PlmErrors.CadNothingToCommit();
        }

        var live = (await boms.ListAsync(
                b => b.ItemId == product.Id
                    && (b.Status == ManufacturingVocabulary.Draft || b.Status == ManufacturingVocabulary.PendingEcoApproval || b.Status == ManufacturingVocabulary.Active),
                cancellationToken).ConfigureAwait(false))
            .OrderByDescending(b => b.Version).FirstOrDefault();
        var revision = session.TargetRevisionId is { } revisionId ? await revisions.GetByIdAsync(revisionId, cancellationToken).ConfigureAwait(false) : null;
        var bom = await committer.CommitAsync(product, live, product.Name, revision?.Revision ?? "A", lines, cancellationToken).ConfigureAwait(false);
        session.TargetMbomId = bom.Id;
        session.Status = PlmVocabulary.CadCommitted;
        session.CommittedAt = clock.UtcNow;
        sessions.Update(session);
        if (revision is not null && string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
        {
            revision.MbomId = bom.Id;
            revisions.Update(revision);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(session, cancellationToken).ConfigureAwait(false);
    }
}
