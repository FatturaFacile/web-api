// <copyright file="GetRmaLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Authorizations;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Handles <see cref="GetRmaLabelQuery"/> (Laravel "RmaController@label"): the HTML of the label of a return that has a waybill.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="gateway">The shipping port.</param>
public sealed class GetRmaLabelQueryHandler(RmaAuthorizationReader reader, IReturnLabelGateway gateway) : IRequestHandler<GetRmaLabelQuery, string>
{
    /// <inheritdoc/>
    public Task<string> Handle(GetRmaLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(GetRmaLabelQuery request, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await gateway.RenderAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
