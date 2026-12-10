// <copyright file="QuoteCpqPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Cpq;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// Reads the inputs of the CPQ routes of a quote: the decision of an approval level, the what-if simulation and the PDF preview.
/// </summary>
public static class QuoteCpqPayload
{
    /// <summary>
    /// Reads and validates the body of the approval of a level; the body is optional.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="body">The JSON body, when sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveQuoteApprovalCommand> ApproveAsync(Guid quoteId, JsonElement? body, IValidator<ApproveQuoteApprovalCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var reader = new JsonFieldReader();
        var command = new ApproveQuoteApprovalCommand(quoteId, IsObject(body) ? reader.ReadString(body!.Value, "rejection_reason").Value : null);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates the body of the rejection of a level.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="body">The JSON body, when sent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectQuoteApprovalCommand> RejectAsync(Guid quoteId, JsonElement? body, IValidator<RejectQuoteApprovalCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var reader = new JsonFieldReader();
        var command = new RejectQuoteApprovalCommand(quoteId, IsObject(body) ? reader.ReadString(body!.Value, "rejection_reason").Value : null);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates the body of a what-if simulation.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SimulateQuoteMarginQuery> SimulateAsync(Guid quoteId, JsonElement body, IValidator<SimulateQuoteMarginQuery> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var reader = new JsonFieldReader();
        var query = new SimulateQuoteMarginQuery(
            quoteId,
            reader.ReadString(body, "mode").Value,
            reader.ReadDecimal(body, "value").Value,
            reader.ReadDecimal(body, "surcharge_amount").Value,
            reader.ReadDecimal(body, "setup_cost").Value,
            reader.ReadDecimal(body, "cost_exchange_rate").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the query string of the PDF preview: "show_technical_details" accepts true, false, 1 and 0 and defaults to true.
    /// </summary>
    /// <param name="quoteId">The quote.</param>
    /// <param name="locale">The language.</param>
    /// <param name="showTechnicalDetails">The raw "show_technical_details" value.</param>
    /// <returns>The query.</returns>
    /// <exception cref="RequestValidationException">"show_technical_details" is not a boolean.</exception>
    public static PreviewQuotePdfQuery PreviewPdf(Guid quoteId, string? locale, string? showTechnicalDetails)
    {
        var show = showTechnicalDetails?.Trim().ToLowerInvariant() switch
        {
            null or "" => true,
            "true" or "1" => true,
            "false" or "0" => false,
            _ => throw RequestValidationException.ForField("show_technical_details", "The show technical details field must be true or false."),
        };
        return new PreviewQuotePdfQuery(quoteId, locale, show);
    }

    private static bool IsObject(JsonElement? body) => body is { ValueKind: JsonValueKind.Object };
}
