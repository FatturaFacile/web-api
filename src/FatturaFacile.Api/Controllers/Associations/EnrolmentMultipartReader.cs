// <copyright file="EnrolmentMultipartReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Associations.Enrolment;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Reads the multipart body of a public enrolment: the fixed fields, "extra[code]" and "documents[id]".</summary>
public static partial class EnrolmentMultipartReader
{
    private static readonly string?[] Accepted = ["1", "true", "on", "yes"];

    [GeneratedRegex(@"^extra\[(?<key>[^\[\]]+)\]$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ExtraKey { get; }

    [GeneratedRegex(@"^documents\[(?<key>[^\[\]]+)\]$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DocumentKey { get; }

    /// <summary>Builds the command of a request.</summary>
    /// <param name="token">The public token.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="ipAddress">The client address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitEnrolmentCommand> ReadAsync(string token, IFormCollection form, string? ipAddress, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return ReadCoreAsync(token, form, ipAddress, cancellationToken);
    }

    private static async Task<SubmitEnrolmentCommand> ReadCoreAsync(string token, IFormCollection form, string? ipAddress, CancellationToken cancellationToken)
    {
        string? Value(string key) => form.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value.ToString()) ? value.ToString().Trim() : null;

        var person = new EnrolmentPerson(
            Value("first_name"),
            Value("last_name"),
            Value("email"),
            Value("phone"),
            Value("birth_date"),
            Value("birth_place"),
            Value("gender"),
            Value("tax_code"),
            Accepted.Contains(Value("privacy_accepted"), StringComparer.Ordinal),
            Value("website"),
            Value("guardian_first_name"),
            Value("guardian_last_name"),
            Value("guardian_email"),
            Value("guardian_phone"),
            Value("guardian_relationship"));

        var extra = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, value) in form)
        {
            var match = ExtraKey.Match(key);
            if (match.Success)
            {
                extra[match.Groups["key"].Value] = value.ToString();
            }
        }

        List<EnrolmentUploadInput> uploads = [];
        foreach (var file in form.Files)
        {
            var match = DocumentKey.Match(file.Name);
            if (match.Success && Guid.TryParse(match.Groups["key"].Value, out var documentId))
            {
                var buffer = new MemoryStream();
                await using (buffer.ConfigureAwait(false))
                {
                    await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                    uploads.Add(new EnrolmentUploadInput(documentId, file.FileName, buffer.ToArray()));
                }
            }
        }

        return new SubmitEnrolmentCommand(token, person, extra, uploads, ipAddress);
    }
}
