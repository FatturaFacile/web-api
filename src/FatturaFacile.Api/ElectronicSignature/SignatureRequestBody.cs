// <copyright file="SignatureRequestBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Api.ElectronicSignature;

/// <summary>The fields and the file of a request that may be JSON or a multipart form.</summary>
/// <param name="Fields">The fields as a JSON object.</param>
/// <param name="File">The uploaded file named "file", if any.</param>
public sealed record SignatureRequestBody(JsonElement Fields, IFormFile? File)
{
    /// <summary>Gets the uploaded file named "certificate" (a PKCS#12 certificate of a provider configuration), if any.</summary>
    public IFormFile? Certificate { get; init; }

    /// <summary>Reads the body of a request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The body; an empty or malformed JSON body has no fields.</returns>
    public static Task<SignatureRequestBody> ReadAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReadCoreAsync(request, cancellationToken);
    }

    private static async Task<SignatureRequestBody> ReadCoreAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
            return new SignatureRequestBody(SignatureFormJson.Build(form), form.Files.GetFile("file")) { Certificate = form.Files.GetFile("certificate") };
        }

        try
        {
            var fields = await JsonSerializer.DeserializeAsync<JsonElement>(request.Body, cancellationToken: cancellationToken).ConfigureAwait(false);
            return new SignatureRequestBody(fields.ValueKind == JsonValueKind.Object ? fields : Empty(), File: null);
        }
        catch (JsonException)
        {
            return new SignatureRequestBody(Empty(), File: null);
        }
    }

    private static JsonElement Empty() => JsonSerializer.SerializeToElement(new Dictionary<string, string>(StringComparer.Ordinal));
}
