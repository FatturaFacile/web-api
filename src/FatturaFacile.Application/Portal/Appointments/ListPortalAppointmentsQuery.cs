// <copyright file="ListPortalAppointmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Appointments;

/// <summary>
/// Lists customer appointments visible in the customer portal via a magic-link token.
/// </summary>
/// <param name="Token">The plaintext magic-link token.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record ListPortalAppointmentsQuery(
    string Token,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<IReadOnlyList<PortalAppointmentDto>>;
