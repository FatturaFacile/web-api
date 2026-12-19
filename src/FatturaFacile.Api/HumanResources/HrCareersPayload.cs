// <copyright file="HrCareersPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Recruiting;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the application a candidate sends from the public careers page (multipart form).</summary>
public static class HrCareersPayload
{
    private static readonly string[] Truthy = ["1", "true", "on", "yes"];

    /// <summary>Reads the form of <see cref="ApplyToJobCommand"/>.</summary>
    /// <param name="slug">The careers slug, from the route.</param>
    /// <param name="jobId">The job opening, from the route.</param>
    /// <param name="cv">The uploaded CV.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApplyToJobCommand> ApplyAsync(string slug, Guid jobId, IFormFile? cv, IFormCollection form, IValidator<ApplyToJobCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return ApplyCoreAsync(slug, jobId, cv, form, validator, cancellationToken);
    }

    /// <summary>Reads an uploaded CV, at most one byte more than the size limit so that an oversized file fails the size rule without being held whole.</summary>
    /// <param name="file">The uploaded file, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The upload, or null when there is no file.</returns>
    public static async Task<EmployeeDocumentUpload?> ReadCvAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        // Only one byte more than the limit is read, so an oversized upload fails the size rule without being held whole.
        var buffer = new byte[(int)Math.Min(file.Length, (CandidateCvRules.MaximumKilobytes * 1024L) + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new EmployeeDocumentUpload(file.FileName, buffer);
    }

    private static async Task<ApplyToJobCommand> ApplyCoreAsync(string slug, Guid jobId, IFormFile? cv, IFormCollection form, IValidator<ApplyToJobCommand> validator, CancellationToken cancellationToken)
    {
        var body = ToJson(form);
        var reader = new JsonFieldReader();
        var command = new ApplyToJobCommand
        {
            Slug = slug,
            JobId = jobId,
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            Email = reader.ReadString(body, "email"),
            Phone = reader.ReadString(body, "phone"),
            CoverLetter = reader.ReadString(body, "cover_letter"),
            Locale = reader.ReadString(body, "locale"),
            ConsentAccepted = reader.ReadBoolean(body, "consent_accepted"),
            ConsentTextVersion = reader.ReadString(body, "consent_text_version"),
            Website = reader.ReadString(body, "website"),
            Cv = await ReadCvAsync(cv, cancellationToken).ConfigureAwait(false),
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static JsonElement ToJson(IFormCollection form) =>
        JsonSerializer.SerializeToElement(form.ToDictionary(
            x => x.Key,
            x => string.Equals(x.Key, "consent_accepted", StringComparison.Ordinal) && Truthy.Contains(x.Value.ToString().Trim(), StringComparer.OrdinalIgnoreCase) ? "1" : x.Value.ToString(),
            StringComparer.Ordinal));
}
