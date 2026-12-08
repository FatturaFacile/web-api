// <copyright file="EbillGatewayResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// Picks the sandbox simulator, or the HTTP client for SIX Paynet and PostFinance. The simulator is never a silent
/// fallback: where it is not allowed, a sandbox issuer is refused.
/// </summary>
/// <param name="http">The HTTP gateway.</param>
/// <param name="sandbox">The simulator.</param>
/// <param name="options">The installation settings.</param>
public sealed class EbillGatewayResolver(HttpEbillGateway http, SandboxEbillGateway sandbox, IOptions<SwissEbillOptions> options)
    : IEbillGatewayResolver
{
    /// <inheritdoc/>
    public IEbillGateway For(string provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        return provider switch
        {
            not EbillProviders.SandboxSimulator => http,
            _ when options.Value.AllowSandboxSimulator == true => sandbox,
            _ => throw new BusinessRuleViolationException(EbillErrors.SandboxNotAllowed, "The sandbox simulator is not available in production."),
        };
    }
}
