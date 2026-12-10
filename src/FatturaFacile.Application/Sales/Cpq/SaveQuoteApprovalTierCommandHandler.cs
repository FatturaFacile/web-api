// <copyright file="SaveQuoteApprovalTierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="SaveQuoteApprovalTierCommand"/>: only the owners and the administrators configure the ladder.
/// </summary>
/// <param name="tiers">The approval tiers.</param>
/// <param name="gate">The authorization rules.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveQuoteApprovalTierCommandHandler(
    IRepository<QuoteApprovalTier> tiers,
    QuoteRoleGate gate,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveQuoteApprovalTierCommand, QuoteApprovalTierDto>
{
    /// <inheritdoc />
    public Task<QuoteApprovalTierDto> Handle(SaveQuoteApprovalTierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(QuoteApprovalTier tier, SaveQuoteApprovalTierCommand command)
    {
        if (command.Level.HasValue || command.Name.HasValue || command.ApproverRole.HasValue)
        {
            tier.Describe(
                command.Level.HasValue ? command.Level.Value!.Value : tier.Level,
                command.Name.HasValue ? command.Name.Value! : tier.Name,
                command.ApproverRole.HasValue ? command.ApproverRole.Value! : tier.ApproverRole);
        }

        if (command.MaxLineDiscountPercent.HasValue || command.MaxGlobalDiscountPercent.HasValue || command.MinMarginPercent.HasValue)
        {
            tier.SetLimits(
                command.MaxLineDiscountPercent.Or(tier.MaxLineDiscountPercent),
                command.MaxGlobalDiscountPercent.Or(tier.MaxGlobalDiscountPercent),
                command.MinMarginPercent.Or(tier.MinMarginPercent));
        }

        if (command.IsActive.HasValue)
        {
            tier.SetActive(command.IsActive.Value ?? tier.IsActive);
        }
    }

    private async Task<QuoteApprovalTierDto> HandleCoreAsync(SaveQuoteApprovalTierCommand command, CancellationToken cancellationToken)
    {
        await gate.EnsureTierManagerAsync(cancellationToken).ConfigureAwait(false);
        QuoteApprovalTier tier;
        if (command.Id is { } id)
        {
            tier = await tiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(QuoteApprovalTier), id);
            Apply(tier, command);
            tiers.Update(tier);
        }
        else
        {
            tier = new QuoteApprovalTier(command.Level.Value!.Value, command.Name.Value!, command.ApproverRole.Value!);
            tier.AssignTenant(tenants.TenantId);
            Apply(tier, command);
            await tiers.AddAsync(tier, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return QuoteApprovalTierDto.From(tier);
    }
}
