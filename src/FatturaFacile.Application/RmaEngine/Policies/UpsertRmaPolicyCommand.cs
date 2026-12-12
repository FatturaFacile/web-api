// <copyright file="UpsertRmaPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Policies;

/// <summary>
/// Creates or changes the return policy of a legal entity ("PUT /api/v1/rma-engine/policies", Laravel "PolicyController@upsert").
/// </summary>
public sealed record UpsertRmaPolicyCommand : ICommand<RmaPolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the legal entity; none for the policy of the whole company.</summary>
    public Optional<Guid?> LegalEntityId { get; init; }

    /// <summary>Gets the fiscal regime ("IT" or "CH").</summary>
    public Optional<string?> FiscalCountry { get; init; }

    /// <summary>Gets the return window, in days.</summary>
    public Optional<int?> ReturnWindowDays { get; init; }

    /// <summary>Gets the warranty, in months.</summary>
    public Optional<int?> WarrantyMonths { get; init; }

    /// <summary>Gets the restocking fee of a commercial return, in percent.</summary>
    public Optional<decimal?> RestockingFeePercent { get; init; }

    /// <summary>Gets the default carrier.</summary>
    public Optional<string?> DefaultCarrierCode { get; init; }

    /// <summary>Gets a value indicating whether a lot or serial number must exist in the stock records (default yes).</summary>
    public Optional<bool?> RequireLotMatch { get; init; }

    /// <summary>Gets a value indicating whether the policy applies (default yes).</summary>
    public Optional<bool?> IsActive { get; init; }
}
