// <copyright file="RejectPrivacyRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Rejects a request that is not closed yet ("POST /api/v1/settings/privacy/data-subject-requests/{id}/reject").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="Reason">The reason communicated to the data subject (GDPR art. 12(4)).</param>
public sealed record RejectPrivacyRequestCommand(Guid Id, string? Reason) : ICommand<PrivacyDataSubjectRequestDto>, ITransactionalRequest;
