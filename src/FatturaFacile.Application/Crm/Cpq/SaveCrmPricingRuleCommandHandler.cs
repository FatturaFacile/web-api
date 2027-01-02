// <copyright file="SaveCrmPricingRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="SaveCrmPricingRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmPricingRuleCommandHandler(
    IRepository<CrmPricingRule> rules,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmPricingRuleCommand, CrmPricingRuleDto>
{
    /// <inheritdoc/>
    public Task<CrmPricingRuleDto> Handle(SaveCrmPricingRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmPricingRuleDto> HandleCoreAsync(SaveCrmPricingRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = request.Id is { } id
            ? await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmPricingRule), id)
            : new CrmPricingRule();
        rule.Name = request.Name ?? rule.Name;
        rule.RuleType = request.RuleType ?? rule.RuleType;
        rule.MinQuantity = request.MinQuantity ?? rule.MinQuantity;
        rule.PartnerTierCode = request.PartnerTierCode.HasValue ? request.PartnerTierCode.Value : rule.PartnerTierCode;
        rule.DiscountPercent = request.DiscountPercent ?? rule.DiscountPercent;
        rule.Priority = request.Priority ?? rule.Priority;
        rule.ValidFrom = request.ValidFrom.HasValue ? request.ValidFrom.Value : rule.ValidFrom;
        rule.ValidTo = request.ValidTo.HasValue ? request.ValidTo.Value : rule.ValidTo;
        rule.IsActive = request.IsActive ?? rule.IsActive;
        if (rule.ValidTo < rule.ValidFrom)
        {
            throw new FieldRuleViolationException("crm_rule_validity", "valid_to", "The end of the validity cannot be before its start.");
        }

        if (request.Id is null)
        {
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rules.Update(rule);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmPricingRuleDto.From(rule);
    }
}
