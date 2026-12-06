// <copyright file="ListLedgerAccountMappingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Lists the cross-standard account mappings ("GET /api/v1/general-ledger/account-mappings"); the list is not paged.
/// </summary>
/// <param name="SourceAccountId">Filter on the source account; also selects the incoming mappings.</param>
/// <param name="SourceStandard">Filter on the source standard.</param>
/// <param name="TargetStandard">Filter on the target standard.</param>
/// <param name="IsActive">Filter on the active flag, when the parameter was sent.</param>
public sealed record ListLedgerAccountMappingsQuery(
    Guid? SourceAccountId = null,
    string? SourceStandard = null,
    string? TargetStandard = null,
    bool? IsActive = null) : IQuery<LedgerAccountMappingsDto>;
