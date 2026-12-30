// <copyright file="IOpenApiInvoiceTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The port to the OpenAPI.com Invoice API.</summary>
public interface IOpenApiInvoiceTransport
{
    /// <summary>Sends a call, retrying transient failures. An error answer is returned, not thrown.</summary>
    /// <param name="target">The environment and credentials.</param>
    /// <param name="request">The call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<OaiGatewayReply> SendAsync(OaiGatewayTarget target, OaiGatewayRequest request, CancellationToken cancellationToken);
}
