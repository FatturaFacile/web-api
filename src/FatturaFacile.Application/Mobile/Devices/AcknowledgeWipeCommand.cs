// <copyright file="AcknowledgeWipeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Called by a revoked device once its local offline cache has been erased: the device session is closed (Laravel
/// "MobileDeviceController@wipeAck").
/// </summary>
public sealed record AcknowledgeWipeCommand : ICommand<bool>, ITransactionalRequest;
