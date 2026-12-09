// <copyright file="ResolveRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.Common;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Handles <see cref="ResolveRuleQuery"/>.
/// </summary>
/// <param name="agents">The agent profiles.</param>
/// <param name="zones">The zone resolver.</param>
/// <param name="resolver">The rule resolver.</param>
/// <param name="rules">The rules.</param>
/// <param name="clock">The clock.</param>
public sealed class ResolveRuleQueryHandler(
    AgentReader agents,
    ZoneResolver zones,
    RuleResolver resolver,
    RuleReader rules,
    IDateTimeProvider clock)
    : IRequestHandler<ResolveRuleQuery, ResolvedRuleDto>
{
    /// <inheritdoc/>
    public Task<ResolvedRuleDto> Handle(ResolveRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid? ParseId(string? value) => string.IsNullOrWhiteSpace(value) ? null : Guid.Parse(value);

    private async Task<ResolvedRuleDto> HandleCoreAsync(ResolveRuleQuery query, CancellationToken cancellationToken)
    {
        var profile = await agents.RequireAsync(Guid.Parse(query.AgentProfileId!), cancellationToken).ConfigureAwait(false);
        var customerId = ParseId(query.CustomerId);
        var on = string.IsNullOrWhiteSpace(query.Date)
            ? DateOnly.FromDateTime(clock.UtcNow)
            : DateOnly.ParseExact(query.Date, ResolveRuleQueryValidator.DateFormat, CultureInfo.InvariantCulture);
        var zoneIds = await zones.ZoneIdsForAsync(customerId, cancellationToken).ConfigureAwait(false);
        var rule = await resolver.ResolveAsync(profile, customerId, ParseId(query.ProductCategoryId), zoneIds, on, cancellationToken).ConfigureAwait(false);
        if (rule is not null)
        {
            var dto = (await rules.AssembleAsync([rule], cancellationToken).ConfigureAwait(false)).Single();
            return new ResolvedRuleDto(dto, FallbackRate: null, zoneIds);
        }

        return new ResolvedRuleDto(Rule: null, await FallbackAsync(profile, cancellationToken).ConfigureAwait(false), zoneIds);
    }

    private async Task<string> FallbackAsync(Domain.AgentCommissions.AgentProfile profile, CancellationToken cancellationToken)
    {
        if (profile.DefaultRate is { } own)
        {
            return DecimalText.Format(own, DecimalText.RateScale);
        }

        var representative = await agents.RepresentativeOfAsync(profile, cancellationToken).ConfigureAwait(false);
        return representative is null ? "0" : DecimalText.Format(representative.DefaultCommissionRate, DecimalText.AmountScale);
    }
}
