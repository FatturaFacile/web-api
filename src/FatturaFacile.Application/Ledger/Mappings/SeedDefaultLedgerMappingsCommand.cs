// <copyright file="SeedDefaultLedgerMappingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Creates the default cross-standard mappings of the chart templates for the accounts of the active tenant, skipping the ones
/// that exist ("POST /api/v1/general-ledger/account-mappings/seed-defaults").
/// </summary>
/// <param name="SourceStandard">The key of the only template to seed, or <see langword="null"/> for every template.</param>
public sealed record SeedDefaultLedgerMappingsCommand(string? SourceStandard = null) : ICommand<int>, ITransactionalRequest;
