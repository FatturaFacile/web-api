// <copyright file="VerifyPrivacyRequestIdentityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Verifies the identity of the requester ("POST /api/v1/settings/privacy/data-subject-requests/{id}/verify-identity").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="Method">The verification method.</param>
/// <param name="Note">The note recorded in the history.</param>
public sealed record VerifyPrivacyRequestIdentityCommand(Guid Id, string? Method, string? Note) : ICommand<PrivacyDataSubjectRequestDto>, ITransactionalRequest;
