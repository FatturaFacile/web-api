// <copyright file="RtiStatementSentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The portal link of a statement and whether it was mailed.</summary>
/// <param name="Sent">The sent.</param>
/// <param name="Email">The email.</param>
/// <param name="PortalUrl">The portal url.</param>
public sealed record RtiStatementSentDto(bool Sent, string Email, string PortalUrl);
