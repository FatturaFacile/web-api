// <copyright file="PagoPaGatewayResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Domain.PagoPaEbillHub;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.PagoPa;

/// <summary>
/// Picks the sandbox simulator, or the HTTP client of the intermediary. The simulator is never a silent fallback: where it is not
/// allowed, a configuration that uses it is refused.
/// </summary>
/// <param name="http">The HTTP gateway.</param>
/// <param name="sandbox">The simulator.</param>
/// <param name="options">The installation settings.</param>
public sealed class PagoPaGatewayResolver(HttpPagoPaGateway http, SandboxPagoPaGateway sandbox, IOptions<PagoPaOptions> options)
    : IPagoPaGatewayResolver
{
    /// <inheritdoc/>
    public IPagoPaGateway For(string provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        return provider switch
        {
            PagoPaProviders.Http => http,
            _ when options.Value.AllowSandbox == true => sandbox,
            _ => throw PagoPaErrors.SandboxNotAllowed(),
        };
    }
}
