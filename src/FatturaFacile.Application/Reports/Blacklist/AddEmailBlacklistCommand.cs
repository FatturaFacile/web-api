// <copyright file="AddEmailBlacklistCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Adds an address to the suppression list of the active company, or updates its reason and note when it is already there.
/// </summary>
/// <param name="Email">The address.</param>
/// <param name="Reason">The reason, see "EmailBlacklistReasons".</param>
/// <param name="Notes">The note, or null.</param>
public sealed record AddEmailBlacklistCommand(string? Email, string? Reason, string? Notes) : ICommand<EmailBlacklistEntryDto>, ITransactionalRequest;
