// <copyright file="SavePrivacyRetentionPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Creates or updates the retention policy of a table ("PUT /api/v1/settings/privacy/retention-policies/{entryKey}").
/// </summary>
/// <param name="EntryKey">The key of the registered table.</param>
/// <param name="RetentionDays">The days after which a row is anonymised (1 to 36500).</param>
/// <param name="IsActive">Whether the policy runs, <see langword="true"/> when <see langword="null"/>.</param>
/// <param name="LegalBasisNote">The legal basis note.</param>
public sealed record SavePrivacyRetentionPolicyCommand(string EntryKey, int? RetentionDays, bool? IsActive, string? LegalBasisNote) : ICommand<PrivacyRetentionPolicyDto>, ITransactionalRequest;
