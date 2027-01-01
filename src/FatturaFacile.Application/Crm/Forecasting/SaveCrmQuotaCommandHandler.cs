// <copyright file="SaveCrmQuotaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Handles <see cref="SaveCrmQuotaCommand"/>.</summary>
/// <param name="quotas">The quotas.</param>
/// <param name="territories">The territories.</param>
/// <param name="references">The references.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmQuotaCommandHandler(
    IRepository<CrmSalesQuota> quotas,
    IRepository<CrmSalesTerritory> territories,
    CrmReferences references,
    CrmQuotaPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmQuotaCommand, CrmQuotaDto>
{
    /// <inheritdoc/>
    public Task<CrmQuotaDto> Handle(SaveCrmQuotaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmQuotaDto> HandleCoreAsync(SaveCrmQuotaCommand request, CancellationToken cancellationToken)
    {
        var quota = request.Id is { } id
            ? await quotas.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmSalesQuota), id)
            : new CrmSalesQuota();

        await references.EnsureMemberAsync(request.UserId, "user_id", cancellationToken).ConfigureAwait(false);
        if (request.TerritoryId.Value is { } territory && !await territories.AnyAsync(t => t.Id == territory, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("territory_id");
        }

        quota.UserId = request.UserId ?? quota.UserId;
        quota.TerritoryId = request.TerritoryId.HasValue ? request.TerritoryId.Value : quota.TerritoryId;
        quota.PeriodStart = request.PeriodStart ?? quota.PeriodStart;
        quota.PeriodEnd = request.PeriodEnd ?? quota.PeriodEnd;
        quota.TargetAmount = request.TargetAmount ?? quota.TargetAmount;
        quota.Currency = request.Currency?.ToUpperInvariant() ?? quota.Currency;
        quota.Notes = request.Notes.HasValue ? request.Notes.Value : quota.Notes;
        if (quota.PeriodEnd < quota.PeriodStart)
        {
            throw new FieldRuleViolationException("crm_period_order", "period_end", "The end cannot precede the start.");
        }

        if (request.Id is null)
        {
            await quotas.AddAsync(quota, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            quotas.Update(quota);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(quota, cancellationToken).ConfigureAwait(false);
    }
}
