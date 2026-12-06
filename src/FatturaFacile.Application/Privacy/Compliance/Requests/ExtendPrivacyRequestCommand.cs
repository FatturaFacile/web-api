// <copyright file="ExtendPrivacyRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Extends the deadline of a request, once ("POST /api/v1/settings/privacy/data-subject-requests/{id}/extend").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="Days">The days added to the deadline (1 to 60).</param>
/// <param name="Reason">The reason of the extension.</param>
public sealed record ExtendPrivacyRequestCommand(Guid Id, int? Days, string? Reason) : ICommand<PrivacyDataSubjectRequestDto>, ITransactionalRequest;
