// <copyright file="ListConsentLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Lists the consent ledger, newest entry first ("GET /api/v1/privacy/consents").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="SubjectIdentifier">Restricts the entries to the data subject with this identifier (matched by hash).</param>
/// <param name="SubjectEntityId">Restricts the entries to a data subject record.</param>
/// <param name="PurposeCode">Restricts the entries to a purpose.</param>
/// <param name="ConsentGranted">Restricts the entries to granted ("true", "1") or withdrawn ("false", "0") consents.</param>
/// <param name="PolicyVersion">Restricts the entries to a policy version.</param>
public sealed record ListConsentLedgerQuery(
    GridRequest Grid,
    string? SubjectIdentifier = null,
    string? SubjectEntityId = null,
    string? PurposeCode = null,
    string? ConsentGranted = null,
    string? PolicyVersion = null)
    : IQuery<GridResult<ConsentLedgerEntryDto>>;
