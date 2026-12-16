// <copyright file="VlmDeviceCreatedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// A lift just registered, with the callback secret that is shown only now (Laravel returns it in "meta.callback_secret").
/// </summary>
/// <param name="Device">The lift.</param>
/// <param name="CallbackSecret">The secret the gateway signs its callbacks with.</param>
public sealed record VlmDeviceCreatedDto(VlmDeviceDto Device, string CallbackSecret);
