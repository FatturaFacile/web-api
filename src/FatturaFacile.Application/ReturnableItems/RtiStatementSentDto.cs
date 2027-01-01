// <copyright file="RtiStatementSentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The portal link of a statement and whether it was mailed.</summary>
public sealed record RtiStatementSentDto(bool Sent, string Email, string PortalUrl);
