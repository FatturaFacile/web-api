// <copyright file="PostBadDebtProvisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="PostBadDebtProvisionCommand"/>.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="poster">The provision poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostBadDebtProvisionCommandHandler(
    CreditManagerGuard guard,
    ITenantCalendar calendar,
    BadDebtProvisionPoster poster,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PostBadDebtProvisionCommand, ProvisionPostResultDto>
{
    /// <inheritdoc/>
    public Task<ProvisionPostResultDto> Handle(PostBadDebtProvisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProvisionPostResultDto> HandleCoreAsync(PostBadDebtProvisionCommand request, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var asOf = request.AsOf.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var outcome = await poster.PostAsync(asOf, ReceivablesQueryRules.NormalizeCurrency(request.Currency.Value), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return outcome.ToDto();
    }
}
