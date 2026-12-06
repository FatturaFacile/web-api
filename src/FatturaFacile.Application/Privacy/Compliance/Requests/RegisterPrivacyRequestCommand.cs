// <copyright file="RegisterPrivacyRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Registers the request of a data subject ("POST /api/v1/settings/privacy/data-subject-requests").
/// </summary>
/// <param name="RequestType">The type ("access", "portability", "rectification", "erasure", "restriction" or "objection").</param>
/// <param name="Regulation">The regulation ("nLPD", "GDPR" or "both"), "nLPD" when <see langword="null"/>.</param>
/// <param name="SubjectType">The kind of subject.</param>
/// <param name="SubjectId">The subject, which must belong to the tenant.</param>
/// <param name="RequesterReference">The reference the requester used.</param>
/// <param name="Notes">The notes.</param>
public sealed record RegisterPrivacyRequestCommand(
    string? RequestType,
    string? Regulation,
    string? SubjectType,
    Guid? SubjectId,
    string? RequesterReference,
    string? Notes) : ICommand<PrivacyDataSubjectRequestDto>, ITransactionalRequest;
