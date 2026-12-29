// <copyright file="ListMessagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The certified inbox.
/// </summary>
/// <param name="AccountId">Mailbox filter.</param>
/// <param name="Direction">Direction filter.</param>
/// <param name="ProviderType">Provider filter.</param>
/// <param name="ActCategory">Kind filter.</param>
/// <param name="UrgencyLevel">Traffic light filter.</param>
/// <param name="TriageStatus">Triage filter.</param>
/// <param name="PreservationState">Preservation filter.</param>
/// <param name="SignatureStatus">Signature filter.</param>
/// <param name="AssignedUserId">Assignee filter.</param>
/// <param name="LinkedEntityType">Linked record type.</param>
/// <param name="LinkedEntityId">Linked record.</param>
/// <param name="DateFrom">First delivery day.</param>
/// <param name="DateTo">Last delivery day.</param>
/// <param name="Escalated">Only escalated.</param>
/// <param name="UnverifiedSignature">Only without valid signature.</param>
/// <param name="Search">Text searched.</param>
/// <param name="Sort">received_at, next_due_at, created_at or amount, with - for descending.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListMessagesQuery(
    string? AccountId,
    string? Direction,
    string? ProviderType,
    string? ActCategory,
    string? UrgencyLevel,
    string? TriageStatus,
    string? PreservationState,
    string? SignatureStatus,
    string? AssignedUserId,
    string? LinkedEntityType,
    string? LinkedEntityId,
    string? DateFrom,
    string? DateTo,
    bool Escalated,
    bool UnverifiedSignature,
    string? Search,
    string? Sort,
    int Page,
    int PerPage) : IRequest<GridPagedResult<MessageDto>>;
