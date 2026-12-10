// <copyright file="UpdatePushTokenCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Stores the FCM or APNs push token of the current device (Laravel "MobileDeviceController@updatePushToken").
/// </summary>
/// <param name="PushToken">The push token.</param>
/// <param name="PushProvider">The provider; the platform decides when it is empty.</param>
/// <param name="AppVersion">The version of the app.</param>
public sealed record UpdatePushTokenCommand(string? PushToken, string? PushProvider, string? AppVersion) : ICommand<MobileDeviceDto>, ITransactionalRequest;
