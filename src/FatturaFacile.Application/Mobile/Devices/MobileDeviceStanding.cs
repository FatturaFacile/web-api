// <copyright file="MobileDeviceStanding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Whether the device a session is bound to may still use the API.
/// </summary>
/// <param name="IsRevoked">Whether the device was revoked.</param>
/// <param name="NeedsWipe">Whether the device still has to confirm the wipe of its offline cache.</param>
public sealed record MobileDeviceStanding(bool IsRevoked, bool NeedsWipe);
