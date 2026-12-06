// <copyright file="StartPrivacyRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Starts the work on a request whose identity was verified ("POST /api/v1/settings/privacy/data-subject-requests/{id}/start").
/// </summary>
/// <param name="Id">The request identifier.</param>
public sealed record StartPrivacyRequestCommand(Guid Id) : ICommand<PrivacyDataSubjectRequestDto>, ITransactionalRequest;
