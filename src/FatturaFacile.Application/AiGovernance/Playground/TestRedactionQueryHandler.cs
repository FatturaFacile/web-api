// <copyright file="TestRedactionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Playground;

/// <summary>
/// Handles <see cref="TestRedactionQuery"/>: nothing the sandbox sees is stored; only the defaults of a company that never opened
/// its settings are.
/// </summary>
/// <param name="policies">The policy of the company.</param>
/// <param name="names">The dictionary of names of the company.</param>
/// <param name="router">The sovereign router.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TestRedactionQueryHandler(AiPolicyProvider policies, TenantNameDictionary names, SovereignRouter router, IUnitOfWork unitOfWork)
    : IRequestHandler<TestRedactionQuery, RedactionPreviewDto>
{
    /// <inheritdoc/>
    public Task<RedactionPreviewDto> Handle(TestRedactionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int Occurrences(string text, string token)
    {
        var count = 0;
        for (var index = text.IndexOf(token, StringComparison.Ordinal); index >= 0; index = text.IndexOf(token, index + token.Length, StringComparison.Ordinal))
        {
            count++;
        }

        return count;
    }

    private async Task<RedactionPreviewDto> HandleCoreAsync(TestRedactionQuery request, CancellationToken cancellationToken)
    {
        var policy = await policies.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var known = await names.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        var dataClass = request.DataSensitivityClass ?? DataSensitivityClasses.Internal;
        var feature = request.FeatureCode ?? FeatureCodes.Copilot;
        var requested = request.RedactionMode ?? policy.DefaultRedactionMode;

        // Audit only sends nothing redacted in the sandbox: the preview always shows the strict view.
        var effective = string.Equals(requested, RedactionModes.AuditOnly, StringComparison.Ordinal) ? RedactionModes.Strict : requested;
        var rules = PolicyRules.Parse(policy.PiiEntityRulesJson);
        var options = new RedactionOptions
        {
            Mode = effective,
            DisabledTypes = [.. PiiEntityTypes.All.Where(type => rules.TryGetValue(type, out var rule) && !rule.Enabled)],
            CustomPatterns = rules.Where(r => r.Value.Patterns.Count > 0).ToDictionary(r => r.Key, r => r.Value.Patterns, StringComparer.Ordinal),
            Persons = known.Persons,
            Organizations = known.Organizations,
        };
        var text = request.Text ?? string.Empty;
        var result = PiiDetectorRedactor.Redact(text, options);
        var category = request.ActionCategory ?? AiGovernanceDefaults.ActionCategoryOf(feature);
        var routedClass = string.Equals(category, ActionCategories.Hr, StringComparison.Ordinal) ? DataSensitivityClasses.Highest(dataClass, DataSensitivityClasses.RestrictedHrHealthLegal) : dataClass;
        var routing = await router.PreviewAsync(policy, routedClass, feature, cancellationToken).ConfigureAwait(false);
        var entities = result.Mapping.Keys.Select(token => new RedactedEntityDto(token, token[1..token.AsSpan().LastIndexOf('_')], Occurrences(result.RedactedText, token))).ToList();
        return new RedactionPreviewDto(text, result.RedactedText, requested, entities, result.Counts, result.EntityCount, routing, policy.RequiresHitlFor(category), category);
    }
}
