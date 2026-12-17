// <copyright file="ActOnMrpProposalsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Applies the action to all the proposals or to none.</summary>
/// <param name="proposals">The proposals.</param>
/// <param name="releaser">The releaser.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ActOnMrpProposalsCommandHandler(
    IRepository<MrpActionProposal> proposals,
    MrpReleaser releaser,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActOnMrpProposalsCommand, MrpActionResultDto>
{
    /// <inheritdoc/>
    public Task<MrpActionResultDto> Handle(ActOnMrpProposalsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Allowed(MrpActionProposal proposal, string action)
    {
        var open = string.Equals(proposal.Status, MrpVocabulary.Proposed, StringComparison.Ordinal) || string.Equals(proposal.Status, MrpVocabulary.Firm, StringComparison.Ordinal);
        var newOrder = MrpVocabulary.NewOrderTypes.Contains(proposal.ProposalType, StringComparer.Ordinal);
        return action switch
        {
            MrpVocabulary.ActionDismiss => open,
            MrpVocabulary.ActionFirm => newOrder && string.Equals(proposal.Status, MrpVocabulary.Proposed, StringComparison.Ordinal),
            _ => open && newOrder,
        };
    }

    private async Task<MrpActionResultDto> HandleCoreAsync(ActOnMrpProposalsCommand request, CancellationToken cancellationToken)
    {
        var ids = request.ProposalIds!.Select(Guid.Parse).ToList();
        var action = request.Action!;
        var rows = await proposals.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        if (rows.Count != ids.Count)
        {
            throw MrpErrors.ProposalNotFound();
        }

        if (rows.FirstOrDefault(p => !Allowed(p, action)) is { } refused)
        {
            throw MrpErrors.ActionNotAllowed(action, refused.Status);
        }

        var documents = new MrpReleaseResult([], []);
        if (string.Equals(action, MrpVocabulary.ActionRelease, StringComparison.Ordinal))
        {
            documents = await releaser.ReleaseAsync(rows, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var firm = string.Equals(action, MrpVocabulary.ActionFirm, StringComparison.Ordinal);
            foreach (var row in rows)
            {
                row.Status = firm ? MrpVocabulary.Firm : MrpVocabulary.Dismissed;
                row.FirmedAt = firm ? clock.UtcNow : row.FirmedAt;
            }
        }

        foreach (var row in rows)
        {
            proposals.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MrpActionResultDto
        {
            Action = action,
            Processed = rows.Count,
            PurchaseRequisitionIds = documents.PurchaseRequisitionIds,
            ProductionOrderIds = documents.ProductionOrderIds,
            Proposals = [.. rows.Select(mapper.Map<MrpProposalDto>)],
        };
    }
}
