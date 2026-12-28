// <copyright file="CheckInTicketPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A ticket code.</summary>
/// <param name="TicketCode">The code.</param>
public sealed record CheckInTicketPayload(
    string? TicketCode);
