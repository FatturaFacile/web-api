// <copyright file="VlmDeviceSecretDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// The new callback secret of a lift, shown once (Laravel "rotateSecret" answer).
/// </summary>
/// <param name="CallbackSecret">The secret the gateway signs its callbacks with.</param>
/// <param name="CallbackUrl">The path the gateway reports to, relative to the host of the API.</param>
public sealed record VlmDeviceSecretDto(string CallbackSecret, string CallbackUrl);
