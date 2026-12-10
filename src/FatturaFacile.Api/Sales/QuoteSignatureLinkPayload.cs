// <copyright file="QuoteSignatureLinkPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Cpq;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// Reads the bodies of the signature link routes: the creation of a link by the company and the signature or the change request
/// of the customer.
/// </summary>
public static class QuoteSignatureLinkPayload
{
    /// <summary>
    /// Reads and validates the body of the creation of a link.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateQuoteSignatureLinkCommand> CreateLinkAsync(Guid quoteId, JsonElement body, IValidator<CreateQuoteSignatureLinkCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var reader = new JsonFieldReader();
        var command = new CreateQuoteSignatureLinkCommand(quoteId, reader.ReadString(body, "locale").Value, reader.ReadInt(body, "validity_hours").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates the body of the signature of a customer.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="ipAddress">The IP address of the customer.</param>
    /// <param name="userAgent">The user agent of the customer.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SignQuotePublicCommand> SignAsync(string token, JsonElement body, string? ipAddress, string? userAgent, IValidator<SignQuotePublicCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var reader = new JsonFieldReader();
        var command = new SignQuotePublicCommand(
            token,
            reader.ReadString(body, "signer_name").Value,
            reader.ReadString(body, "signer_role").Value,
            reader.ReadString(body, "purchase_order_number").Value,
            reader.ReadString(body, "signature_type").Value,
            reader.ReadString(body, "signature_data").Value,
            reader.ReadStringList(body, "selected_optional_item_ids").Value,
            reader.ReadBoolean(body, "accept_terms").Value,
            ipAddress,
            userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates the body of the change request of a customer.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="ipAddress">The IP address of the customer.</param>
    /// <param name="userAgent">The user agent of the customer.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RequestPublicQuoteChangesCommand> RequestChangesAsync(string token, JsonElement body, string? ipAddress, string? userAgent, IValidator<RequestPublicQuoteChangesCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var reader = new JsonFieldReader();
        var command = new RequestPublicQuoteChangesCommand(token, reader.ReadString(body, "message").Value, ipAddress, userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
