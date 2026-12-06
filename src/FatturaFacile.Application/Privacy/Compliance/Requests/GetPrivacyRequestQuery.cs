// <copyright file="GetPrivacyRequestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Gets a data subject request with its history ("GET /api/v1/settings/privacy/data-subject-requests/{id}").
/// </summary>
/// <param name="Id">The request identifier.</param>
public sealed record GetPrivacyRequestQuery(Guid Id) : IQuery<PrivacyDataSubjectRequestDto>;
