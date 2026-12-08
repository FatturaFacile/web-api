// <copyright file="EbillBulkVerifyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissEbill.Customers;
using FluentValidation;

namespace FatturaFacile.Api.SwissEbill;

/// <summary>
/// The body of a bulk verification: the customers to check (all when none is named) and the cache bypass.
/// </summary>
public static class EbillBulkVerifyPayload
{
    /// <summary>
    /// Reads the command. A value that is not a UUID is kept as an empty id, reported as an unknown customer.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BulkVerifyEbillCustomersCommand> ReadAsync(JsonElement body, IValidator<BulkVerifyEbillCustomersCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var ids = reader.ReadStringList(body, "customer_ids").Value?.Select(ParseId).ToList() ?? [];
        var command = new BulkVerifyEbillCustomersCommand(ids, reader.ReadBoolean(body, "force_refresh").Value ?? false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Guid ParseId(string value) => Guid.TryParse(value, out var id) ? id : Guid.Empty;
}
