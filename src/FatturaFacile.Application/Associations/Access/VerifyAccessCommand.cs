// <copyright file="VerifyAccessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Access;

/// <summary>
/// Verifies a QR code or badge at an association access reader device.
/// </summary>
/// <param name="DeviceKey">The X-Device-Key header value.</param>
/// <param name="DeviceSecret">The X-Device-Secret header value.</param>
/// <param name="Credential">The presented QR payload or badge UID.</param>
/// <param name="Direction">Optional scan direction override ("in" or "out").</param>
public sealed record VerifyAccessCommand(
    string? DeviceKey,
    string? DeviceSecret,
    string Credential,
    string? Direction) : IRequest<VerifyAccessResultDto>;
