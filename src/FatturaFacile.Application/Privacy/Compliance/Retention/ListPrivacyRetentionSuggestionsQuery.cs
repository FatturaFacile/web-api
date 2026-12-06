// <copyright file="ListPrivacyRetentionSuggestionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Lists the suggested retention periods ("GET /api/v1/settings/privacy/retention-suggestions").
/// </summary>
public sealed record ListPrivacyRetentionSuggestionsQuery : IQuery<IReadOnlyList<PrivacyRetentionSuggestionDto>>;
