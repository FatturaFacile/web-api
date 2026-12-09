// <copyright file="AiAuditDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// What an audit entry is about: the actor, the subject, the provider, the confidence and the data of the event.
/// </summary>
/// <param name="ActorUserId">The person who caused the event.</param>
/// <param name="SubjectType">The type of the record the event is about.</param>
/// <param name="SubjectId">The record the event is about.</param>
/// <param name="Provider">The provider involved.</param>
/// <param name="Model">The model involved.</param>
/// <param name="Confidence">The confidence of the proposal involved.</param>
/// <param name="PayloadJson">The data of the event, a JSON object without personal data.</param>
public sealed record AiAuditDetails(
    Guid? ActorUserId = null,
    string? SubjectType = null,
    string? SubjectId = null,
    string? Provider = null,
    string? Model = null,
    decimal? Confidence = null,
    string? PayloadJson = null);
