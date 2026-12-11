// <copyright file="ContractObligationDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// The details of an obligation or milestone besides its kind, title and due day.
/// </summary>
/// <param name="Description">The description, or null.</param>
/// <param name="ResponsibleParty">Who is in charge, or null for the company itself (on a change: keep the stored value).</param>
/// <param name="OwnerUserId">The user in charge, or null.</param>
/// <param name="Amount">The amount of a milestone, or null.</param>
/// <param name="Currency">The currency of the amount, or null.</param>
/// <param name="RemindDaysBefore">The reminder window, or null for the default (on a change: keep the stored value).</param>
public sealed record ContractObligationDetails(
    string? Description,
    string? ResponsibleParty,
    Guid? OwnerUserId,
    decimal? Amount,
    string? Currency,
    int? RemindDaysBefore);
