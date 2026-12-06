// <copyright file="RecordConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Appends a consent or a withdrawal to the ledger ("POST /api/v1/privacy/consents").
/// </summary>
/// <param name="SubjectType">The kind of data subject.</param>
/// <param name="SubjectEntityId">The identifier of the record of the data subject.</param>
/// <param name="SubjectIdentifier">The identifier (e-mail) of the data subject, stored only as a keyed hash.</param>
/// <param name="PurposeCode">The purpose ("NEWSLETTER", upper case letters, digits and underscores).</param>
/// <param name="ConsentGranted">Whether the consent is granted or withdrawn.</param>
/// <param name="PolicyVersion">The privacy policy version.</param>
/// <param name="ProofChannel">The capture channel.</param>
/// <param name="CapturedAt">The capture instant (UTC), now when not given.</param>
/// <param name="IpAddress">The IP address of the capture; the caller IP when not given.</param>
/// <param name="UserAgent">The user agent of the capture; the caller user agent when not given.</param>
public sealed record RecordConsentCommand(
    string? SubjectType,
    string? SubjectEntityId,
    string? SubjectIdentifier,
    string? PurposeCode,
    bool? ConsentGranted,
    string? PolicyVersion,
    string? ProofChannel,
    DateTime? CapturedAt,
    string? IpAddress,
    string? UserAgent)
    : ICommand<ConsentLedgerEntryDto>, ITransactionalRequest;
