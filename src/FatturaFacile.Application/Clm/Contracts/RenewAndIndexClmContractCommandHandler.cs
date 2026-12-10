// <copyright file="RenewAndIndexClmContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="RenewAndIndexClmContractCommand"/>: the term moves on, the notice deadline is calculated again, the value
/// is indexed and the indexation is passed on to the linked blanket orders.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="links">The linked records.</param>
/// <param name="indexation">The indexation service.</param>
/// <param name="resolver">The linked record resolver.</param>
/// <param name="recorder">The version recorder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RenewAndIndexClmContractCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmLinkedRecord> links,
    ClmIndexationService indexation,
    IClmLinkedRecordResolver resolver,
    ClmVersionRecorder recorder,
    ClmPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<RenewAndIndexClmContractCommand, ClmContractDto>
{
    /// <inheritdoc/>
    public Task<ClmContractDto> Handle(RenewAndIndexClmContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Date(DateOnly? day) => day?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Four(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static DateOnly NewEnd(ClmContractAgreement contract, DateOnly currentEnd, DateOnly? requested)
    {
        var newEnd = requested
            ?? (contract.RenewalTermMonths is > 0 ? currentEnd.AddMonths(contract.RenewalTermMonths.Value) : throw ClmErrors.RenewalTermRequired());
        return newEnd > currentEnd ? newEnd : throw ClmErrors.NewEndDateMustBeLater();
    }

    private async Task<ClmContractDto> HandleCoreAsync(RenewAndIndexClmContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!ClmContractStatuses.CanBeRenewed(contract.Status))
        {
            throw ClmErrors.CannotRenew(contract.Status);
        }

        if (string.Equals(contract.RenewalType, ClmRenewalTypes.Perpetual, StringComparison.Ordinal) || contract.InitialEndDate is not { } currentEnd)
        {
            throw ClmErrors.PerpetualCannotRenew();
        }

        var newEnd = NewEnd(contract, currentEnd, command.NewEndDate);
        var percentage = command.IndexationPercentage
            ?? contract.IndexationPercentage
            ?? await indexation.LatestPublishedPercentageAsync(contract.IndexationRule, cancellationToken).ConfigureAwait(false);
        var indexed = ClmIndexationService.Apply(contract.TotalContractValue, contract.IndexationRule, percentage);
        var isIndexed = !string.Equals(contract.IndexationRule, ClmIndexationRules.None, StringComparison.Ordinal);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        contract.Renew(newEnd, indexed.NewValue, isIndexed ? indexed.AppliedPercentage : null, now, isIndexed ? today.AddYears(1) : null);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await recorder.RecordAsync(
            contract,
            "Contract renewed & indexed",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["mode"] = "manual",
                ["previous_end_date"] = Date(currentEnd),
                ["new_end_date"] = Date(newEnd),
                ["new_cancellation_date"] = contract.LastValidCancellationDate is { } deadline ? Date(deadline) : null,
                ["old_total_value"] = Four(indexed.OldValue),
                ["new_total_value"] = Four(indexed.NewValue),
                ["applied_indexation_percentage"] = Four(indexed.AppliedPercentage),
            },
            documentFileId: null,
            cancellationToken).ConfigureAwait(false);
        if (isIndexed)
        {
            var linkRows = await links.ListAsync(l => l.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
            _ = await resolver.PropagateIndexationAsync(linkRows, indexed.AppliedPercentage, now, cancellationToken).ConfigureAwait(false);
        }

        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, cancellationToken).ConfigureAwait(false);
    }
}
