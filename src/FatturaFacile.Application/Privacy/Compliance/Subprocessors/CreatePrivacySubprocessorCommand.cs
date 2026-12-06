// <copyright file="CreatePrivacySubprocessorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Subprocessors;

/// <summary>
/// Registers a subprocessor, with the Swiss nLPD adequacy check of its country ("POST /api/v1/settings/privacy/subprocessors").
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="ServiceType">The kind of service.</param>
/// <param name="CountryCode">The ISO country code (two letters).</param>
/// <param name="SafeguardMechanism">The safeguard, "adequacy_decision" or "scc_fdpic" by the country when <see langword="null"/>.</param>
/// <param name="DpaSignedAt">The date the data processing agreement was signed.</param>
/// <param name="IsActive">Whether the subprocessor is in use, <see langword="true"/> when <see langword="null"/>.</param>
public sealed record CreatePrivacySubprocessorCommand(string? Name, string? ServiceType, string? CountryCode, string? SafeguardMechanism, DateTime? DpaSignedAt, bool? IsActive) : ICommand<PrivacySubprocessorDto>, ITransactionalRequest;
