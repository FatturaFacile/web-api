// <copyright file="ContractObligationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Obligations;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.ContractRegister;

/// <summary>
/// The legacy query string filters of the obligation list. They are read as text and checked by the validator, so that a wrong value
/// answers 422 like the legacy request.
/// </summary>
public sealed class ContractObligationQuery
{
    /// <summary>Gets the kind of contract to keep: customer or supplier.</summary>
    [FromQuery(Name = "contract_kind")]
    public string? ContractKind { get; init; }

    /// <summary>Gets the contract to keep.</summary>
    [FromQuery(Name = "contract_id")]
    public string? ContractId { get; init; }

    /// <summary>Gets the kind of item to keep: obligation or milestone.</summary>
    [FromQuery(Name = "type")]
    public string? Type { get; init; }

    /// <summary>Gets the state to keep: open, completed or waived.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets the owner to keep.</summary>
    [FromQuery(Name = "owner_user_id")]
    public string? OwnerUserId { get; init; }

    /// <summary>Gets the number of days (0 to 3650) within which the open items to keep fall due.</summary>
    [FromQuery(Name = "due_within_days")]
    public string? DueWithinDays { get; init; }

    /// <summary>Gets the switch that keeps the open items past their due day.</summary>
    [FromQuery(Name = "overdue")]
    public string? Overdue { get; init; }

    /// <summary>Builds the filter of the list.</summary>
    /// <returns>The filter.</returns>
    public ContractObligationFilter ToFilter() => new(ContractKind, ContractId, Type, Status, OwnerUserId, DueWithinDays, Overdue);
}
