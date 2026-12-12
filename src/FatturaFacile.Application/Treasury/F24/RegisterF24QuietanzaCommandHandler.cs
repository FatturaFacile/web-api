// <copyright file="RegisterF24QuietanzaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Settles the ledger, consumes the compensated credits and stores the receipt.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="poster">The settlement postings.</param>
/// <param name="credits">The credit register.</param>
/// <param name="files">The file store.</param>
/// <param name="actor">The acting user and clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterF24QuietanzaCommandHandler(
    IRepository<F24Delegation> delegations,
    F24DelegationStore store,
    F24SettlementPoster poster,
    IRepository<F24TaxCredit> credits,
    ITreasuryFileStore files,
    ClosingActor actor,
    IUnitOfWork unitOfWork) : IRequestHandler<RegisterF24QuietanzaCommand, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(RegisterF24QuietanzaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(RegisterF24QuietanzaCommand request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(delegation.Status, F24DelegationStatuses.Settled, StringComparison.Ordinal))
        {
            await SettleAsync(delegation, rows, request, cancellationToken).ConfigureAwait(false);
        }

        if (request.Receipt is { } receipt && delegation.QuietanzaFilePath is null)
        {
            var name = TreasuryUploadRules.SafeName(receipt.FileName);
            var path = $"f24/quietanza/{delegation.TenantId:N}/{delegation.Id:N}-{name}";
            await files.SaveAsync(path, receipt.Content, cancellationToken).ConfigureAwait(false);
            delegation.QuietanzaFileName = name;
            delegation.QuietanzaFilePath = path;
            delegations.Update(delegation);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return store.Present(delegation, rows);
    }

    private async Task SettleAsync(F24Delegation delegation, IReadOnlyList<F24DelegationLine> rows, RegisterF24QuietanzaCommand request, CancellationToken cancellationToken)
    {
        if (!F24DelegationGuard.IsExported(delegation))
        {
            throw F24Errors.NotExported();
        }

        delegation.QuietanzaDate = request.QuietanzaDate.Value!.Value;
        delegation.QuietanzaProtocol = request.QuietanzaProtocol.Value;
        delegation.QuietanzaBankReference = request.QuietanzaBankReference.Value;
        var journals = await poster.SettleAsync(delegation, rows, cancellationToken).ConfigureAwait(false);
        await ConsumeCreditsAsync(rows, cancellationToken).ConfigureAwait(false);
        delegation.Status = F24DelegationStatuses.Settled;
        delegation.SettledAt = actor.UtcNow;
        delegation.SettledBy = actor.Id;
        delegation.SubmittedAt ??= actor.UtcNow;
        delegation.SettlementJournalId = journals.SettlementJournalId;
        delegation.CompensationJournalId = journals.CompensationJournalId;
        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ConsumeCreditsAsync(IReadOnlyList<F24DelegationLine> rows, CancellationToken cancellationToken)
    {
        var used = rows.Where(l => l.CreditAmount > 0m).GroupBy(l => (l.TaxCode, Year: l.ReferenceYear ?? string.Empty)).ToList();
        if (used.Count == 0)
        {
            return;
        }

        var register = await credits.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        foreach (var group in used)
        {
            var credit = register.FirstOrDefault(c => string.Equals(c.TaxCode, group.Key.TaxCode, StringComparison.Ordinal) && string.Equals(c.ReferenceYear, group.Key.Year, StringComparison.Ordinal));
            if (credit is not null)
            {
                credit.UsedAmount += group.Sum(l => l.CreditAmount);
                credits.Update(credit);
            }
        }
    }
}
