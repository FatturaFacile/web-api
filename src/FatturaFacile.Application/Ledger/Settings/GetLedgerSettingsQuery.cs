// <copyright file="GetLedgerSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// Gets the ledger settings of the tenant.
/// </summary>
public sealed record GetLedgerSettingsQuery : IQuery<LedgerSettingsDto>;
