// <copyright file="UpdateBiometricCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Records whether the biometric unlock is enrolled on the current device (Laravel "MobileDeviceController@updateBiometric").
/// </summary>
/// <param name="BiometricEnrolled">Whether the unlock is enrolled.</param>
public sealed record UpdateBiometricCommand(bool? BiometricEnrolled) : ICommand<MobileDeviceDto>, ITransactionalRequest;
