// <copyright file="CreditCustomerLimitPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The fields of the request body that sets the credit limit of a customer profile.
/// </summary>
public sealed class CreditCustomerLimitPayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdateCustomerCreditLimitCommand _template;

    private CreditCustomerLimitPayload(JsonFieldReader reader, UpdateCustomerCreditLimitCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CreditCustomerLimitPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new UpdateCustomerCreditLimitCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            CreditLimit = reader.ReadDecimal(body, "credit_limit"),
        };
        return new CreditCustomerLimitPayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateCustomerCreditLimitCommand> EnsureTypesAsync(IValidator<UpdateCustomerCreditLimitCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);
}
