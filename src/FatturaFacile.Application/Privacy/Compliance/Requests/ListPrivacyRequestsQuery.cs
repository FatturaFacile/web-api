// <copyright file="ListPrivacyRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Lists the data subject requests of the tenant, newest first ("GET /api/v1/settings/privacy/data-subject-requests").
/// </summary>
/// <param name="Status">Only the requests in this status.</param>
/// <param name="Overdue">Only the open requests past their deadline.</param>
public sealed record ListPrivacyRequestsQuery(string? Status, bool Overdue) : IQuery<IReadOnlyList<PrivacyDataSubjectRequestDto>>;
