// <copyright file="DashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Figures of the command center.
/// </summary>
/// <param name="Urgency">Open deadlines by traffic light.</param>
/// <param name="EscalatedOver24h">Escalated acts nobody took charge of.</param>
/// <param name="Unassigned">Unassigned messages.</param>
/// <param name="Unacknowledged">Open messages nobody acknowledged.</param>
/// <param name="UnverifiedSignatures">Messages without a valid signature.</param>
/// <param name="PendingPreservation">Messages waiting for preservation.</param>
/// <param name="OverdueDeadlines">Expired open deadlines.</param>
/// <param name="Accounts">The mailboxes.</param>
public sealed record DashboardDto(
    IReadOnlyDictionary<string, int> Urgency,
    [property: System.Text.Json.Serialization.JsonPropertyName("escalated_over_24h")] int EscalatedOver24h,
    int Unassigned,
    int Unacknowledged,
    int UnverifiedSignatures,
    int PendingPreservation,
    int OverdueDeadlines,
    IReadOnlyList<DashboardAccountDto> Accounts);
