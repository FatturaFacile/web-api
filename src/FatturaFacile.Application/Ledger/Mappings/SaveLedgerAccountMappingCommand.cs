// <copyright file="SaveLedgerAccountMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Creates a mapping ("POST /api/v1/general-ledger/account-mappings") or replaces one
/// ("PUT|PATCH /api/v1/general-ledger/account-mappings/{mapping}"), like Laravel "StoreAccountMappingRequest": both routes
/// write the whole payload, and a field that is not sent takes its default.
/// </summary>
/// <param name="Id">The mapping to replace, or <see langword="null"/> to create one.</param>
public sealed record SaveLedgerAccountMappingCommand(Guid? Id = null) : ICommand<LedgerAccountMappingDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the source account (required, must exist in the tenant).
    /// </summary>
    public Guid? SourceAccountId { get; init; }

    /// <summary>
    /// Gets the target account (must exist in the tenant and differ from the source account).
    /// </summary>
    public Guid? TargetAccountId { get; init; }

    /// <summary>
    /// Gets the source standard (at most 50 characters); it defaults to the template of the source account, then "custom".
    /// </summary>
    public string? SourceStandard { get; init; }

    /// <summary>
    /// Gets the target standard (required, at most 50 characters).
    /// </summary>
    public string? TargetStandard { get; init; }

    /// <summary>
    /// Gets the code of the target account (required, at most 50 characters).
    /// </summary>
    public string? TargetAccountCode { get; init; }

    /// <summary>
    /// Gets the name of the target account (required, at most 255 characters).
    /// </summary>
    public string? TargetAccountName { get; init; }

    /// <summary>
    /// Gets the kind of mapping; it defaults to "direct".
    /// </summary>
    public string? MappingType { get; init; }

    /// <summary>
    /// Gets a value indicating whether the mapping can be navigated back; it defaults to true.
    /// </summary>
    public bool? IsBidirectional { get; init; }

    /// <summary>
    /// Gets the share of the source balance (0.01 to 100); it defaults to 100.
    /// </summary>
    public decimal? AllocationPercentage { get; init; }

    /// <summary>
    /// Gets the free notes (at most 2000 characters).
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets a value indicating whether the mapping is in force; it defaults to true.
    /// </summary>
    public bool? IsActive { get; init; }
}
