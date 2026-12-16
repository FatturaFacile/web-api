// <copyright file="GetWorklistQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>Gets the worklist of the collectors: the cases still being worked, the ones with an action due first.</summary>
/// <param name="Mine">Whether to keep only the cases of the current user.</param>
/// <param name="CollectorId">The collector whose cases to keep, as sent; ignored when <paramref name="Mine"/> is set.</param>
/// <param name="DueOnly">Whether to keep only the cases with an action due today or earlier.</param>
public sealed record GetWorklistQuery(bool Mine, string? CollectorId, bool DueOnly) : IQuery<IReadOnlyList<WorklistItemDto>>;
