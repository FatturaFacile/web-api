// <copyright file="GetAccountingSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Accounting;

/// <summary>Reads the accounts of the manufacturing postings.</summary>
public sealed record GetAccountingSettingsQuery : IQuery<AccountingSettingsDto>;
