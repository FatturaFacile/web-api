// <copyright file="ListAccountDefaultsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.AccountDefaults;

/// <summary>Lists the ledger account of every posting role.</summary>
public sealed record ListAccountDefaultsQuery : IQuery<IReadOnlyList<AccountDefaultDto>>;
