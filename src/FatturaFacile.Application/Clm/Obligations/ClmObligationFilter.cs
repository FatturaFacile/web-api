// <copyright file="ClmObligationFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// The filters of the obligation compliance list. The contract and the owner narrow the counters too.
/// </summary>
/// <param name="ContractId">The contract to keep, or null.</param>
/// <param name="OwnerUserId">The owner to keep, or null.</param>
/// <param name="Status">The state to keep, or null.</param>
/// <param name="ObligationType">The kind to keep, or null.</param>
/// <param name="DueWithinDays">When given, keeps the pending and in-progress obligations due within this number of days.</param>
public sealed record ClmObligationFilter(Guid? ContractId, Guid? OwnerUserId, string? Status, string? ObligationType, int? DueWithinDays);
