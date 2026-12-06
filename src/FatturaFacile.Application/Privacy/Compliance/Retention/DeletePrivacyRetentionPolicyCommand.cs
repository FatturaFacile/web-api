// <copyright file="DeletePrivacyRetentionPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Deletes the retention policy of a table ("DELETE /api/v1/settings/privacy/retention-policies/{entryKey}").
/// </summary>
/// <param name="EntryKey">The key of the registered table.</param>
public sealed record DeletePrivacyRetentionPolicyCommand(string EntryKey) : ICommand<Unit>, ITransactionalRequest;
