// <copyright file="RevokeDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Lost phone: the owner revokes one of the devices, administrators with the device administration access can revoke any device;
/// a local cache wipe is requested (Laravel "MobileDeviceController@revoke").
/// </summary>
/// <param name="Id">The device session.</param>
public sealed record RevokeDeviceCommand(Guid Id) : ICommand<MobileDeviceDto>, ITransactionalRequest;
