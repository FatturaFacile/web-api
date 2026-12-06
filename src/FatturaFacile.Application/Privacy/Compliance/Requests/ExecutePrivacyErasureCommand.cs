// <copyright file="ExecutePrivacyErasureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Executes the erasure of the subject of an erasure request in one step ("POST /api/v1/settings/privacy/data-subject-requests/{id}/execute-erasure").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="IpAddress">The IP address of the caller, written to the sensitive access log.</param>
public sealed record ExecutePrivacyErasureCommand(Guid Id, string? IpAddress) : ICommand<PrivacyDataSubjectRequestDto>, ITransactionalRequest;
