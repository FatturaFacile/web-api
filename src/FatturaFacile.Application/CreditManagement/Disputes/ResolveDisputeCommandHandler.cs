// <copyright file="ResolveDisputeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>
/// Handles <see cref="ResolveDisputeCommand"/> (Laravel "DisputeService::resolve"). The credit note itself is issued in the
/// invoicing module: the dispute only records the amount credited.
/// </summary>
/// <param name="disputes">The disputes.</param>
/// <param name="cases">The cases.</param>
/// <param name="engine">The case engine.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ResolveDisputeCommandHandler(
    IRepository<CreditDispute> disputes,
    IRepository<CreditCollectionCase> cases,
    CollectionCaseEngine engine,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork,
    DisputePresenter presenter) : IRequestHandler<ResolveDisputeCommand, DisputeDto>
{
    /// <inheritdoc/>
    public Task<DisputeDto> Handle(ResolveDisputeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DisputeDto> HandleCoreAsync(ResolveDisputeCommand command, CancellationToken cancellationToken)
    {
        var dispute = await disputes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.DisputeNotFound();
        if (!CreditDisputeStatuses.Undecided.Contains(dispute.Status, StringComparer.Ordinal))
        {
            throw CreditManagementErrors.DisputeNotOpen();
        }

        var outcome = command.Outcome.Value!;
        decimal? credited = null;
        if (string.Equals(outcome, CreditDisputeStatuses.Upheld, StringComparison.Ordinal))
        {
            credited = command.CreditedAmount.Value is { } given ? ReceivablesMath.Round(given) : null;
            if (credited is null or <= 0m)
            {
                throw CreditManagementErrors.DisputeCreditRequired();
            }

            if (credited > dispute.DisputedAmount)
            {
                throw CreditManagementErrors.DisputeCreditExceeds(dispute.DisputedAmount.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        dispute.Status = outcome;
        dispute.CreditedAmount = credited;
        dispute.ResolvedOn = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        dispute.ResolutionNote = command.ResolutionNote.Value;
        disputes.Update(dispute);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (dispute.CaseId is { } caseId && await cases.GetByIdAsync(caseId, cancellationToken).ConfigureAwait(false) is { } owner)
        {
            _ = await engine.RefreshAsync(owner, cancellationToken).ConfigureAwait(false);
        }

        return await presenter.PresentAsync(dispute, cancellationToken).ConfigureAwait(false);
    }
}
