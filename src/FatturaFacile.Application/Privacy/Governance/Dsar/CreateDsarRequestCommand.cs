// <copyright file="CreateDsarRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Registers a data subject access request ("POST /api/v1/privacy/dsar"); it gets the next "DSAR-{year}-{nnnn}" number
/// and a 30 day statutory deadline.
/// </summary>
/// <param name="SubjectType">The kind of data subject.</param>
/// <param name="SubjectEntityId">The identifier of the record of the data subject.</param>
/// <param name="SubjectEmail">The e-mail of the data subject.</param>
/// <param name="SubjectFullName">The full name of the data subject.</param>
/// <param name="RequestType">The kind of request.</param>
/// <param name="ReceivedAt">The reception instant (UTC), now when not given.</param>
/// <param name="AuditNotes">The audit notes.</param>
public sealed record CreateDsarRequestCommand(
    string? SubjectType,
    string? SubjectEntityId,
    string? SubjectEmail,
    string? SubjectFullName,
    string? RequestType,
    DateTime? ReceivedAt,
    string? AuditNotes)
    : ICommand<DsarRequestDto>, ITransactionalRequest;
