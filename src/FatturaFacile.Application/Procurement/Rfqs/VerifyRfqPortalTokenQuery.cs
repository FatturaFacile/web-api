// <copyright file="VerifyRfqPortalTokenQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Checks the token of an invitation before the request body is looked at (the portal answers a bad token before a bad payload,
/// like the Laravel "ValidateRfqInvitationToken" middleware).
/// </summary>
/// <param name="Token">The invitation token.</param>
public sealed record VerifyRfqPortalTokenQuery(string? Token) : IQuery<Guid>;
