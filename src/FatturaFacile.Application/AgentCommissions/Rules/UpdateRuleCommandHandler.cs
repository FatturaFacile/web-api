// <copyright file="UpdateRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Handles <see cref="UpdateRuleCommand"/>.
/// </summary>
/// <param name="references">The checks of the referenced records.</param>
/// <param name="tiers">The tier writer.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRuleCommandHandler(
    AgentCommissionReferences references,
    RuleTierWriter tiers,
    RuleReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRuleCommand, RuleDto>
{
    /// <inheritdoc/>
    public Task<RuleDto> Handle(UpdateRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RuleDto> HandleCoreAsync(UpdateRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await references.RequireRuleReferencesAsync(
            command.AgentProfileId.Value,
            command.ProductCategoryId.Value,
            command.CustomerId.Value,
            command.ZoneId.Value,
            cancellationToken).ConfigureAwait(false);
        var replaceTiers = command.Tiers.HasValue;
        var bands = replaceTiers ? command.Bands() : await tiers.BandsOfAsync(rule.Id, cancellationToken).ConfigureAwait(false);
        RuleTierWriter.Assert(
            command.RateType.Value ?? rule.RateType,
            command.Rate.HasValue ? command.Rate.Value : rule.Rate,
            command.FixedAmount.HasValue ? command.FixedAmount.Value : rule.FixedAmount,
            bands);
        command.ApplyTo(rule);
        if (replaceTiers)
        {
            await tiers.ReplaceAsync(rule.Id, bands, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(rule.Id, cancellationToken).ConfigureAwait(false);
    }
}
