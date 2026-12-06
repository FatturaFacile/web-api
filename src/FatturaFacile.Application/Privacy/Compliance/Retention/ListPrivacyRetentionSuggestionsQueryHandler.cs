// <copyright file="ListPrivacyRetentionSuggestionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Handles <see cref="ListPrivacyRetentionSuggestionsQuery"/>: the suggestions are operational practice, not a legal
/// requirement, and never applied automatically.
/// </summary>
/// <param name="policies">The policy repository.</param>
public sealed class ListPrivacyRetentionSuggestionsQueryHandler(IRepository<PrivacyRetentionPolicy> policies)
    : IRequestHandler<ListPrivacyRetentionSuggestionsQuery, IReadOnlyList<PrivacyRetentionSuggestionDto>>
{
    /// <summary>
    /// The legal standing of every suggestion.
    /// </summary>
    public const string Basis = "Operational suggestion, not a legal requirement and not verified against any statute: to be confirmed by the data protection officer.";

    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacyRetentionSuggestionDto>> Handle(ListPrivacyRetentionSuggestionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacyRetentionSuggestionDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var current = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        List<PrivacyRetentionSuggestionDto> list = [];
        foreach (var suggestion in PrivacySuggestedRetention.All)
        {
            var entry = PersonalDataRegistry.Find(suggestion.EntryKey);
            if (entry is not { SupportsRetentionPolicy: true })
            {
                continue;
            }

            var policy = current.FirstOrDefault(p => string.Equals(p.EntryKey, suggestion.EntryKey, StringComparison.Ordinal));
            list.Add(new PrivacyRetentionSuggestionDto(
                suggestion.EntryKey,
                entry.Label,
                entry.PersonalColumns,
                entry.AgeColumn,
                suggestion.Days,
                suggestion.Rationale,
                RequiresConfirmation: true,
                AppliedAutomatically: false,
                Basis,
                policy is null ? null : new PrivacySuggestionPolicyDto(policy.RetentionDays, policy.IsActive)));
        }

        return list;
    }
}
