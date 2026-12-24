// <copyright file="CreateTaxMatrixRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="CreateTaxMatrixRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateTaxMatrixRuleCommandHandler(IRepository<TaxMatrixRule> rules, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateTaxMatrixRuleCommand, TaxMatrixRuleDto>
{
    /// <inheritdoc/>
    public Task<TaxMatrixRuleDto> Handle(CreateTaxMatrixRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxMatrixRuleDto> HandleCoreAsync(CreateTaxMatrixRuleCommand request, CancellationToken cancellationToken)
    {
        var row = new TaxMatrixRule
        {
            RuleCode = request.RuleCode!,
            SellerCountry = request.SellerCountry!.ToUpperInvariant(),
            BuyerCountry = string.IsNullOrEmpty(request.BuyerCountry) ? null : request.BuyerCountry.ToUpperInvariant(),
            BuyerCountryGroup = request.BuyerCountryGroup,
            BuyerType = request.BuyerType!,
            VatValidationStatus = request.VatValidationStatus!,
            ProductCategory = request.ProductCategory!,
            Regime = request.Regime!,
            RateType = request.RateType!,
            Uncl5305CategoryCode = request.Uncl5305CategoryCode!,
            NaturaIvaCode = request.NaturaIvaCode,
            VatexCode = request.VatexCode,
            ExemptionReasonKey = request.ExemptionReasonKey,
            LegalNoticeKey = request.LegalNoticeKey,
            ThresholdAmount = request.ThresholdAmount,
            ThresholdCurrency = request.ThresholdCurrency?.ToUpperInvariant(),
            Priority = request.Priority!.Value,
            ValidFrom = request.ValidFrom!.Value,
            ValidTo = request.ValidTo,
        };
        await rules.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaxMatrixRuleDto>(row);
    }
}
