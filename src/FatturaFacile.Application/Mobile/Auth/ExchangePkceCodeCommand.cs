// <copyright file="ExchangePkceCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Mobile.Devices;

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// Step 2 of the PKCE flow: redeems the authorization code with the verifier, registers the device and issues the bearer tokens
/// (Laravel "MobileAuthController@token").
/// </summary>
/// <param name="Code">The authorization code.</param>
/// <param name="CodeVerifier">The code verifier of the client.</param>
/// <param name="DeviceId">The identifier the app generated for the installation.</param>
/// <param name="DeviceName">The name of the device.</param>
/// <param name="Platform">The platform.</param>
/// <param name="AppVersion">The version of the app.</param>
/// <param name="BiometricEnrolled">Whether the biometric unlock is enrolled.</param>
/// <param name="PushToken">The push token.</param>
/// <param name="PushProvider">The push provider.</param>
public sealed record ExchangePkceCodeCommand(
    string? Code,
    string? CodeVerifier,
    string? DeviceId,
    string? DeviceName,
    string? Platform,
    string? AppVersion,
    bool? BiometricEnrolled,
    string? PushToken,
    string? PushProvider) : ICommand<PkceTokenDto>, ITransactionalRequest, IDeviceRegistration;
