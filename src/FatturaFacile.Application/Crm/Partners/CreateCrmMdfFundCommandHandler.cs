// <copyright file="CreateCrmMdfFundCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="CreateCrmMdfFundCommand"/>.</summary>
/// <param name="funds">The funds.</param>
/// <param name="partners">The partners.</param>
/// <param name="tiers">The tiers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCrmMdfFundCommandHandler(
    IRepository<CrmMdfFund> funds,
    IRepository<CrmPartner> partners,
    IRepository<CrmPartnerTier> tiers,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCrmMdfFundCommand, CrmMdfFundDto>
{
    /// <inheritdoc/>
    public Task<CrmMdfFundDto> Handle(CreateCrmMdfFundCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmMdfFundDto> HandleCoreAsync(CreateCrmMdfFundCommand request, CancellationToken cancellationToken)
    {
        var partner = await partners.GetByIdAsync(request.PartnerId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CrmReferences.Unknown("partner_id");
        var partnerId = partner.Id;
        var year = request.FiscalYear!.Value;
        if (await funds.AnyAsync(f => f.PartnerId == partnerId && f.FiscalYear == year, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("crm_fund_exists", "fiscal_year", "The partner already has a fund for this year.");
        }

        var amount = request.AllocatedAmount;
        if (amount is null)
        {
            var tier = (partner.TierId is { } key ? await tiers.GetByIdAsync(key, cancellationToken).ConfigureAwait(false) : null)
                ?? throw new FieldRuleViolationException("crm_fund_without_tier", "allocated_amount", "Give an amount: the partner has no tier to accrue from.");
            amount = Math.Round(partner.ClosedRevenue * tier.MdfPercent / 100m, 2, MidpointRounding.ToZero);
        }

        var fund = new CrmMdfFund
        {
            PartnerId = partnerId,
            FiscalYear = year,
            AllocatedAmount = amount.Value,
            Currency = request.Currency?.ToUpperInvariant() ?? "EUR",
        };
        await funds.AddAsync(fund, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmMdfFundDto.From(fund, [], partner);
    }
}
