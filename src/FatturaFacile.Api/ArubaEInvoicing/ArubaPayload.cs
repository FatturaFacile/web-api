// <copyright file="ArubaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.DocumentManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Application.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Api.ArubaEInvoicing;

/// <summary>Reads the bodies of the requests of the Aruba e-invoicing module.</summary>
public static class ArubaPayload
{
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
