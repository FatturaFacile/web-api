// <copyright file="CreateRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Handles <see cref="CreateRuleCommand"/>.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="references">The checks of the referenced records.</param>
/// <param name="tiers">The tier writer.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRuleCommandHandler(
    IRepository<CommissionRule> rules,
    AgentCommissionReferences references,
    RuleTierWriter tiers,
    RuleReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRuleCommand, RuleDto>
{
    /// <inheritdoc/>
    public Task<RuleDto> Handle(CreateRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RuleDto> HandleCoreAsync(CreateRuleCommand command, CancellationToken cancellationToken)
    {
        await references.RequireRuleReferencesAsync(
            command.AgentProfileId.Value,
            command.ProductCategoryId.Value,
            command.CustomerId.Value,
            command.ZoneId.Value,
            cancellationToken).ConfigureAwait(false);
        var bands = command.Bands();
        var rateType = command.RateType.Value!;
        RuleTierWriter.Assert(rateType, command.Rate.Value, command.FixedAmount.Value, bands);
        var rule = new CommissionRule(command.Name.Value!, rateType);
        command.ApplyTo(rule);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        await tiers.ReplaceAsync(rule.Id, bands, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(rule.Id, cancellationToken).ConfigureAwait(false);
    }
}
