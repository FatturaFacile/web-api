// <copyright file="ReceiveOaiWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Stores a callback of OpenAPI.com. The secret of the headers is the only credential.</summary>
/// <param name="Slug">The unguessable slug of the address.</param>
/// <param name="Secret">The secret presented by the caller.</param>
/// <param name="HeaderEvent">The event named by a header.</param>
/// <param name="Body">The raw body.</param>
public sealed record ReceiveOaiWebhookCommand(string Slug, string? Secret, string? HeaderEvent, ReadOnlyMemory<byte> Body) : IRequest<OaiWebhookReceiptDto>
{
    /// <summary>Describes the command without its secret and body.</summary>
    /// <returns>The description.</returns>
    public override string ToString() => nameof(ReceiveOaiWebhookCommand);
}
