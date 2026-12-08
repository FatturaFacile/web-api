// <copyright file="EbillLinkPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissEbill.Customers;
using FluentValidation;

namespace FatturaFacile.Api.SwissEbill;

/// <summary>
/// The body of a customer link.
/// </summary>
public static class EbillLinkPayload
{
    /// <summary>
    /// Reads the command.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LinkEbillCustomerCommand> ReadAsync(Guid customerId, JsonElement body, IValidator<LinkEbillCustomerCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LinkEbillCustomerCommand(customerId, reader.ReadString(body, "participant_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
