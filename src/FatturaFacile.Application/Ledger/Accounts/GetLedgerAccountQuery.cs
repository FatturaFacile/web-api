// <copyright file="GetLedgerAccountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Gets an account with breadcrumbs and mappings ("GET /api/v1/general-ledger/accounts/{account}").
/// </summary>
/// <param name="Id">The account identifier.</param>
public sealed record GetLedgerAccountQuery(Guid Id) : IQuery<LedgerAccountDetailDto>;
