// <copyright file="RegisterDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Registers the device the current token is used from, for the tokens issued by the classic login (Laravel
/// "MobileDeviceController@register").
/// </summary>
/// <param name="DeviceId">The identifier the app generated for the installation.</param>
/// <param name="DeviceName">The name of the device.</param>
/// <param name="Platform">The platform.</param>
/// <param name="AppVersion">The version of the app.</param>
/// <param name="BiometricEnrolled">Whether the biometric unlock is enrolled.</param>
/// <param name="PushToken">The push token.</param>
/// <param name="PushProvider">The push provider.</param>
public sealed record RegisterDeviceCommand(
    string? DeviceId,
    string? DeviceName,
    string? Platform,
    string? AppVersion,
    bool? BiometricEnrolled,
    string? PushToken,
    string? PushProvider) : ICommand<MobileDeviceDto>, ITransactionalRequest, IDeviceRegistration;
