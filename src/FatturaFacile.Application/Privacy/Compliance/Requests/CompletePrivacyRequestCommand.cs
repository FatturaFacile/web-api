// <copyright file="CompletePrivacyRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Completes a request in progress ("POST /api/v1/settings/privacy/data-subject-requests/{id}/complete").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="ResponseSummary">The written response to the data subject.</param>
public sealed record CompletePrivacyRequestCommand(Guid Id, string? ResponseSummary) : ICommand<PrivacyDataSubjectRequestDto>, ITransactionalRequest;
