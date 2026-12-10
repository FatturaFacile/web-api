// <copyright file="CurrentDeviceResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Finds the device the request comes from: the device bound to the session of the access token first, then the device named in
/// the "X-Device-Id" header (Laravel "ResolvesMobileContext::currentDevice").
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="current">What the request says about the device.</param>
/// <param name="user">The signed-in user.</param>
public sealed class CurrentDeviceResolver(IRepository<MobileDeviceSession> devices, ICurrentDevice current, ICurrentUserService user)
{
    /// <summary>The code of the problem of a request that needs a registered device.</summary>
    public const string DeviceNotRegisteredCode = "device_not_registered";

    /// <summary>Finds the device of the request.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device, or <see langword="null"/> when the request does not come from a registered device.</returns>
    public async Task<MobileDeviceSession?> FindAsync(CancellationToken cancellationToken)
    {
        if (user.UserId is not { } userId)
        {
            return null;
        }

        if (current.UserSessionId is { } sessionId)
        {
            var bound = (await devices.ListAsync(d => d.UserId == userId && d.UserSessionId == sessionId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (bound is not null)
            {
                return bound;
            }
        }

        var deviceId = current.DeviceId;
        return string.IsNullOrWhiteSpace(deviceId)
            ? null
            : (await devices.ListAsync(d => d.UserId == userId && d.DeviceId == deviceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
    }

    /// <summary>Gets the device of the request, or refuses the request with a 428 problem.</summary>
    /// <param name="message">The English message of the problem.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device.</returns>
    /// <exception cref="PreconditionRequiredException">The request does not come from a registered device.</exception>
    public async Task<MobileDeviceSession> RequireAsync(string message, CancellationToken cancellationToken) =>
        await FindAsync(cancellationToken).ConfigureAwait(false) ?? throw new PreconditionRequiredException(DeviceNotRegisteredCode, message);
}
