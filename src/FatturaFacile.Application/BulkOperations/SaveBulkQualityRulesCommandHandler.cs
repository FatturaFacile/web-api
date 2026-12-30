// <copyright file="SaveBulkQualityRulesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="SaveBulkQualityRulesCommand"/>.</summary>
/// <param name="rules">The rule loader.</param>
/// <param name="repository">The saved rules.</param>
/// <param name="texts">The texts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveBulkQualityRulesCommandHandler(
    BulkQualityRules rules,
    IRepository<BulkDataQualityRule> repository,
    BulkTexts texts,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveBulkQualityRulesCommand, BulkQualityRulesDto>
{
    /// <inheritdoc/>
    public Task<BulkQualityRulesDto> Handle(SaveBulkQualityRulesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private static string? ConfigText(JsonElement? config) => config is { ValueKind: not JsonValueKind.Null } value ? value.GetRawText() : null;

    private async Task<BulkQualityRulesDto> HandleCoreAsync(SaveBulkQualityRulesInput input, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(input.EntityType)!;
        var effective = await rules.ForAsync(entity, cancellationToken).ConfigureAwait(false);
        foreach (var (rule, index) in input.Rules!.Select((r, i) => (r, i)))
        {
            if (!effective.Knows(rule.RuleType!, rule.RuleCode!))
            {
                var name = new Dictionary<string, string>(StringComparer.Ordinal) { ["rule"] = $"{rule.RuleType}:{rule.RuleCode}" };
                throw await texts.RejectionAsync($"rules.{index.ToString(CultureInfo.InvariantCulture)}.rule_code", "unknown_rule", cancellationToken, name).ConfigureAwait(false);
            }
        }

        var key = entity.Key;
        var saved = (await repository.ListAsync(r => r.EntityType == key, cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => (r.RuleType, r.RuleCode));

        // A rule listed twice takes its last setting.
        foreach (var rule in input.Rules!.GroupBy(r => (r.RuleType!, r.RuleCode!)).Select(g => g.Last()))
        {
            var severity = rule.Severity ?? effective[rule.RuleType!, rule.RuleCode!].Severity;
            var exists = saved.TryGetValue((rule.RuleType!, rule.RuleCode!), out var row);
            row ??= new BulkDataQualityRule { EntityType = key, RuleType = rule.RuleType!, RuleCode = rule.RuleCode! };
            row.IsEnabled = rule.IsEnabled!.Value;
            row.Severity = severity;
            row.ConfigJson = ConfigText(rule.Config);
            if (exists)
            {
                repository.Update(row);
            }
            else
            {
                await repository.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BulkQualityRulesDto.From(key, await rules.ForAsync(entity, cancellationToken).ConfigureAwait(false));
    }
}
