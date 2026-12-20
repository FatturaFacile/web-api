// <copyright file="ArubaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.DocumentManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FluentValidation;

namespace FatturaFacile.Api.ArubaEInvoicing;

/// <summary>Reads the bodies of the requests of the Aruba e-invoicing module.</summary>
public static class ArubaPayload
{
    private static readonly string[] Truthy = ["1", "true", "on", "yes"];
    private static readonly string[] Booleans = ["1", "0", "true", "false"];

    /// <summary>Reads the body of <see cref="RequestArubaDownloadCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RequestArubaDownloadCommand> DownloadAsync(JsonElement body, IValidator<RequestArubaDownloadCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RequestArubaDownloadCommand(
            reader.ReadString(body, "direction").Value,
            reader.ReadNullableGuidList(body, "ids").Value,
            reader.ReadStringList(body, "types").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SendArubaEsitoCommand"/>.</summary>
    /// <param name="id">The received invoice.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SendArubaEsitoCommand> EsitoAsync(Guid id, JsonElement body, IValidator<SendArubaEsitoCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SendArubaEsitoCommand(id, reader.ReadString(body, "esito").Value, reader.ReadString(body, "description").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SimulateArubaNotificationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SimulateArubaNotificationCommand> NotificationAsync(JsonElement body, IValidator<SimulateArubaNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SimulateArubaNotificationCommand(reader.ReadGuid(body, "transmission_id").Value, reader.ReadString(body, "notification_type").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SimulateArubaReceivedInvoiceCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SimulateArubaReceivedInvoiceCommand> ReceivedInvoiceAsync(JsonElement body, IValidator<SimulateArubaReceivedInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SimulateArubaReceivedInvoiceCommand(
            reader.ReadString(body, "country_receiver").Value,
            reader.ReadString(body, "vatcode_receiver").Value,
            reader.ReadString(body, "fiscalcode_receiver").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of a search of the invoices Aruba keeps.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static ArubaInvoiceSearch Search(string direction, QueryReader query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ArubaInvoiceSearch(
            direction,
            query.ReadDate("creation_start_date"),
            query.ReadDate("creation_end_date"),
            query.ReadInt("page"),
            query.ReadInt("size"),
            query.ReadText("sender_country"),
            query.ReadText("sender_vatcode"),
            query.ReadText("sender_fiscalcode"),
            query.ReadText("receiver_country"),
            query.ReadText("receiver_vatcode"),
            query.ReadText("receiver_fiscalcode"),
            query.ReadText("status"),
            query.ReadText("document_type"),
            query.ReadDate("modified_start_date"),
            query.ReadDate("modified_end_date"));
    }

    /// <summary>Reads a flag of the query string the way Laravel does: "1", "true", "on" and "yes" are true, anything else is false.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The parameter.</param>
    /// <returns>The flag.</returns>
    public static bool Flag(QueryReader query, string key)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.ReadText(key) is { } text && Truthy.Contains(text, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Reads a flag that must be a boolean: "1", "0", "true" or "false".</summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The parameter.</param>
    /// <returns>The flag; <see langword="false"/> when the parameter is missing.</returns>
    /// <exception cref="RequestValidationException">The value is not a boolean.</exception>
    public static bool StrictFlag(QueryReader query, string key)
    {
        ArgumentNullException.ThrowIfNull(query);
        var text = query.ReadText(key);
        return text is not null && !Booleans.Contains(text, StringComparer.OrdinalIgnoreCase)
            ? throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [key] = [$"The {key} field must be true or false."] })
            : Flag(query, key);
    }

    /// <summary>Reads the form of <see cref="SubmitArubaFinancialCommunicationCommand"/>.</summary>
    /// <param name="file">The uploaded file.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<SubmitArubaFinancialCommunicationCommand> FinancialCommunicationAsync(
        IFormFile? file,
        IFormCollection form,
        IValidator<SubmitArubaFinancialCommunicationCommand> validator,
        CancellationToken cancellationToken)
    {
        var body = DmsFormJson.ToJson(form);
        var reader = new JsonFieldReader();
        var content = await UploadedBytesReader.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var command = new SubmitArubaFinancialCommunicationCommand(
            reader.ReadString(body, "comunication_type").Value,
            file?.FileName,
            content,
            reader.ReadString(body, "aruba_user_id").Value);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}
