// <copyright file="Rfc3161PreservationTimestamper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Text;
using FatturaFacile.Application.DocumentTrust;

namespace FatturaFacile.Infrastructure.DocumentTrust;

/// <summary>Asks a time stamp authority for an RFC 3161 time stamp of the SHA-256 hash of a package.</summary>
/// <param name="client">The HTTP client; it does not follow redirects and refuses non-public addresses.</param>
public sealed class Rfc3161PreservationTimestamper(HttpClient client) : IPreservationTimestamper
{
    private const string QueryType = "application/timestamp-query";
    private const string ReplyType = "application/timestamp-reply";
    private const int NonceBytes = 16;
    private const int Sha256Bytes = 32;

    /// <inheritdoc/>
    public Task<PreservationTimestampReceipt> StampAsync(string sha256Hex, PreservationTimestampAuthority authority, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sha256Hex);
        ArgumentNullException.ThrowIfNull(authority);
        return StampCoreAsync(sha256Hex, authority, cancellationToken);
    }

    private async Task<PreservationTimestampReceipt> StampCoreAsync(string sha256Hex, PreservationTimestampAuthority authority, CancellationToken cancellationToken)
    {
        byte[] hash;
        try
        {
            hash = Convert.FromHexString(sha256Hex);
        }
        catch (FormatException exception)
        {
            throw new PreservationTimestampException("The hash to stamp is not hexadecimal.", exception);
        }

        if (hash.Length != Sha256Bytes || !Uri.TryCreate(authority.Url, UriKind.Absolute, out var uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            throw new PreservationTimestampException("The time stamp request needs a SHA-256 hash and an https address.");
        }

        var request = Rfc3161TimestampRequest.CreateFromHash(hash, HashAlgorithmName.SHA256, nonce: RandomNumberGenerator.GetBytes(NonceBytes));
        using var message = new HttpRequestMessage(HttpMethod.Post, uri) { Content = new ByteArrayContent(request.Encode()) };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue(QueryType);
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(ReplyType));
        if (!string.IsNullOrEmpty(authority.Username) || !string.IsNullOrEmpty(authority.Password))
        {
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(authority.Username + ":" + authority.Password));
            message.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        }

        try
        {
            using var response = await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
            _ = response.EnsureSuccessStatusCode();
            var reply = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
            var token = request.ProcessResponse(reply, out _);
            return new PreservationTimestampReceipt(Convert.ToBase64String(token.AsSignedCms().Encode()), token.TokenInfo.Timestamp.UtcDateTime);
        }
        catch (Exception exception) when (exception is HttpRequestException or CryptographicException || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new PreservationTimestampException("The time stamp service did not return a valid time stamp.", exception);
        }
    }
}
