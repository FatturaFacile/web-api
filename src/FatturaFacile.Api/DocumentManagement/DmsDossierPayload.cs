// <copyright file="DmsDossierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Api.DocumentManagement;

/// <summary>Reads the form of the dossier upload into a command.</summary>
public static class DmsDossierPayload
{
    private static readonly string[] FileFields = ["files", "files[]"];

    /// <summary>Reads the form of <see cref="UploadDossierDocumentsCommand"/>.</summary>
    /// <param name="type">The type of the record.</param>
    /// <param name="id">The record.</param>
    /// <param name="form">The form with the files and the fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UploadDossierDocumentsCommand> UploadAsync(string type, Guid id, IFormCollection form, IValidator<UploadDossierDocumentsCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return UploadCoreAsync(type, id, form, validator, cancellationToken);
    }

    private static async Task<UploadDossierDocumentsCommand> UploadCoreAsync(string type, Guid id, IFormCollection form, IValidator<UploadDossierDocumentsCommand> validator, CancellationToken cancellationToken)
    {
        var body = DmsFormJson.ToJson(form);
        var reader = new JsonFieldReader();
        var files = new List<DmsUpload>();
        foreach (var file in form.Files.Where(f => FileFields.Contains(f.Name, StringComparer.Ordinal)))
        {
            files.Add((await DmsDocumentPayload.ReadFileAsync(file, cancellationToken).ConfigureAwait(false))!);
        }

        var command = new UploadDossierDocumentsCommand(
            type,
            id,
            files,
            reader.ReadString(body, "document_type").Value,
            reader.ReadGuid(body, "folder_id").Value,
            reader.ReadBoolean(body, "is_confidential").Value,
            reader.ReadString(body, "comment").Value,
            reader.ReadBoolean(body, "allow_duplicate").Value,
            reader.ReadNullableGuidList(body, "tag_ids").Value);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}
