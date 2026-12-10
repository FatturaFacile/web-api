// <copyright file="ListMyDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Lists the devices registered by the signed-in user, the most recently active first (Laravel "MobileDeviceController@index").
/// </summary>
public sealed record ListMyDevicesQuery : IQuery<IReadOnlyList<MobileDeviceDto>>;
