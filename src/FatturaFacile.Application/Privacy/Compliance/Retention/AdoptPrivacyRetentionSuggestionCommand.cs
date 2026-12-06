// <copyright file="AdoptPrivacyRetentionSuggestionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Creates the retention policy of a table from its suggestion ("POST /api/v1/settings/privacy/retention-suggestions/{entryKey}/adopt").
/// </summary>
/// <param name="EntryKey">The key of the registered table.</param>
/// <param name="Confirm">Must be accepted: the company confirms the suggestion.</param>
/// <param name="RetentionDays">The days instead of the suggested ones (1 to 36500).</param>
/// <param name="Activate">Whether the policy runs at once, <see langword="false"/> when <see langword="null"/>.</param>
public sealed record AdoptPrivacyRetentionSuggestionCommand(string EntryKey, bool? Confirm, int? RetentionDays, bool? Activate) : ICommand<PrivacyRetentionPolicyDto>, ITransactionalRequest;
