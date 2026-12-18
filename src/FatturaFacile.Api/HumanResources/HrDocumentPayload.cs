// <copyright file="HrDocumentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Documents;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the multipart forms of the personnel file uploads.</summary>
public static class HrDocumentPayload
{
    /// <summary>Reads the form of <see cref="UploadEmployeeDocumentCommand"/>.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<UploadEmployeeDocumentCommand> UploadAsync(Guid id, IFormFile? upload, IFormCollection form, IValidator<UploadEmployeeDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var body = ToJson(form);
        var reader = new JsonFieldReader();
        var command = new UploadEmployeeDocumentCommand
        {
            EmployeeId = id,
            File = await ReadFileAsync(upload, cancellationToken).ConfigureAwait(false),
            DocumentType = reader.ReadString(body, "document_type"),
            Title = reader.ReadString(body, "title"),
            IssueDate = reader.ReadDateOnly(body, "issue_date"),
            ExpiryDate = reader.ReadDateOnly(body, "expiry_date"),
            RetentionUntil = reader.ReadDateOnly(body, "retention_until"),
            ContainsHealthData = reader.ReadBoolean(body, "contains_health_data"),
            IsConfidential = reader.ReadBoolean(body, "is_confidential"),
            VisibleToEmployee = reader.ReadBoolean(body, "visible_to_employee"),
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the form of <see cref="AddDocumentVersionCommand"/>.</summary>
    /// <param name="id">The current version.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<AddDocumentVersionCommand> VersionAsync(Guid id, IFormFile? upload, IFormCollection form, IValidator<AddDocumentVersionCommand> validator, CancellationToken cancellationToken)
    {
        var body = ToJson(form);
        var reader = new JsonFieldReader();
        var command = new AddDocumentVersionCommand
        {
            Id = id,
            File = await ReadFileAsync(upload, cancellationToken).ConfigureAwait(false),
            Title = reader.ReadString(body, "title"),
            IssueDate = reader.ReadDateOnly(body, "issue_date"),
            ExpiryDate = reader.ReadDateOnly(body, "expiry_date"),
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads an uploaded file into memory, never more than one byte past the size limit.</summary>
    /// <param name="file">The uploaded file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The upload, or <see langword="null"/> when nothing was sent.</returns>
    public static async Task<EmployeeDocumentUpload?> ReadFileAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        // Only one byte more than the limit is read, so an oversized upload fails the size rule without being held whole.
        var buffer = new byte[(int)Math.Min(file.Length, (DocumentFileRules.MaxKilobytes * 1024L) + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new EmployeeDocumentUpload(file.FileName, buffer);
    }

    private static JsonElement ToJson(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return JsonSerializer.SerializeToElement(form.ToDictionary(x => x.Key, x => x.Value.ToString(), StringComparer.Ordinal));
    }
}
