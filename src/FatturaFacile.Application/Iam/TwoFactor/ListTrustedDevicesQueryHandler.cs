// <copyright file="ListTrustedDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Handles <see cref="ListTrustedDevicesQuery"/>.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="devices">The trusted device repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTrustedDevicesQueryHandler(ICurrentUserService currentUser, IRepository<TrustedDevice> devices, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<ListTrustedDevicesQuery, IReadOnlyList<TrustedDeviceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TrustedDeviceDto>> Handle(ListTrustedDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<TrustedDeviceDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var now = clock.UtcNow;
        var rows = await devices.ListAsync(d => d.UserId == userId && d.ExpiresAt > now, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(d => d.CreatedAt).Select(mapper.Map<TrustedDeviceDto>)];
    }
}
