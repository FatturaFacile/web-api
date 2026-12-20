// <copyright file="DocumentTrustSealPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Api.DocumentTrust;

/// <summary>Reads the bodies of the requests that seal documents and sign them.</summary>
public static class DocumentTrustSealPayload
{
    /// <summary>Reads the body of <see cref="SealJournalBookCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SealJournalBookCommand> JournalBookAsync(JsonElement body, IValidator<SealJournalBookCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SealJournalBookCommand(
            reader.ReadGuid(body, "fiscal_year_id").Value,
            reader.ReadDateOnly(body, "from").Value,
            reader.ReadDateOnly(body, "to").Value,
            reader.ReadGuid(body, "folder_id").Value,
            reader.ReadGuid(body, "package_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SealPayslipsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SealPayslipsCommand> PayslipsAsync(JsonElement body, IValidator<SealPayslipsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SealPayslipsCommand(
            reader.ReadInt(body, "year").Value,
            reader.ReadInt(body, "month").Value,
            reader.ReadGuid(body, "folder_id").Value,
            reader.ReadGuid(body, "package_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SignDocumentCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SignDocumentCommand> SignAsync(JsonElement body, IValidator<SignDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SignDocumentCommand(reader.ReadString(body, "document_type").Value, reader.ReadGuid(body, "document_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
