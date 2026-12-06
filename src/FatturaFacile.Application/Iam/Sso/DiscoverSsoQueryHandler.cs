// <copyright file="DiscoverSsoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Handles <see cref="DiscoverSsoQuery"/>: a malformed domain is a 422 on "domain".
/// </summary>
/// <param name="directory">The domain directory.</param>
public sealed class DiscoverSsoQueryHandler(ISsoDomainDirectory directory) : IRequestHandler<DiscoverSsoQuery, SsoDiscoveryDto?>
{
    /// <inheritdoc/>
    public Task<SsoDiscoveryDto?> Handle(DiscoverSsoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string DomainOf(DiscoverSsoQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Domain))
        {
            return request.Domain.Trim().ToLowerInvariant();
        }

        var email = request.Email!.Trim();
        var at = email.AsSpan().LastIndexOf('@');
        return (at >= 0 ? email[(at + 1)..] : email).ToLowerInvariant();
    }

    private async Task<SsoDiscoveryDto?> HandleCoreAsync(DiscoverSsoQuery request, CancellationToken cancellationToken)
    {
        var domain = DomainOf(request);
        return SsoValidationRules.IsDomain(domain)
            ? await directory.FindAsync(domain, cancellationToken).ConfigureAwait(false)
            : throw RequestValidationException.ForField("domain", "The domain is not valid.");
    }
}
