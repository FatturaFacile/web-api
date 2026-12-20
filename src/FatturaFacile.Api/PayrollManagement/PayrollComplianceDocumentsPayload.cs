// <copyright file="PayrollComplianceDocumentsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the bodies of the withholding statement, Swissdec and payslip link routes.</summary>
public static class PayrollComplianceDocumentsPayload
{
    private static readonly JsonElement EmptyObject = JsonElement.Parse("{}");

    /// <summary>Reads the body of <see cref="CloseWithholdingStatementCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<CloseWithholdingStatementCommand> CloseStatementAsync(JsonElement? body, IValidator<CloseWithholdingStatementCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new CloseWithholdingStatementCommand(
            reader.ReadInt(json, "year").Value,
            reader.ReadString(json, "period_type").Value,
            reader.ReadInt(json, "period").Value,
            reader.ReadString(json, "canton").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="TransmitSwissdecDeclarationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<TransmitSwissdecDeclarationCommand> TransmitAsync(JsonElement? body, IValidator<TransmitSwissdecDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var json = Body(body);
        var reader = new JsonFieldReader();
        var command = new TransmitSwissdecDeclarationCommand(reader.ReadInt(json, "year").Value, reader.ReadString(json, "version").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="OpenPayslipLinkQuery"/>.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid query.</returns>
    public static Task<OpenPayslipLinkQuery> OpenPayslipAsync(string token, JsonElement? body, IValidator<OpenPayslipLinkQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new OpenPayslipLinkQuery(token, reader.ReadDateOnly(Body(body), "birth_date").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the content of a tariff file from a form (the "file" or the "content" field) or from a JSON body ("content").</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or null when none was sent.</returns>
    public static Task<string?> ReadTariffContentAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReadTariffCoreAsync(request, cancellationToken);
    }

    private static async Task<string?> ReadTariffCoreAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
            if (form.Files["file"] is { } file)
            {
                var stream = file.OpenReadStream();
                await using (stream.ConfigureAwait(false))
                {
                    using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                    return await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
                }
            }

            return form["content"].ToString() is { Length: > 0 } text ? text : null;
        }

        try
        {
            var json = await request.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
            return json.ValueKind == JsonValueKind.Object && json.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.String
                ? content.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonElement Body(JsonElement? sent) => sent is { ValueKind: JsonValueKind.Object } json ? json : EmptyObject;
}
