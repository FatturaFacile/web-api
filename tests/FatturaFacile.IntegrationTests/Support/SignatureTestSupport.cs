// <copyright file="SignatureTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the electronic signature tests: creating envelopes by upload, the public signing calls and the shape of the bodies.
/// </summary>
public static class SignatureTestSupport
{
    /// <summary>The root of the authenticated routes.</summary>
    public const string Root = "/api/v1/signatures";

    /// <summary>The root of the signing link routes.</summary>
    public const string Public = "/api/v1/public/sign";

    /// <summary>The route that verifies a document.</summary>
    public const string Verify = "/api/v1/public/signatures/verify";

    /// <summary>The content of the uploaded documents.</summary>
    public const string Document = "%PDF-1.4\n% a contract to sign\n%%EOF\n";

    /// <summary>Builds the form fields of one recipient.</summary>
    /// <param name="index">The position in the list.</param>
    /// <param name="name">The full name.</param>
    /// <param name="email">The e-mail address.</param>
    /// <param name="phone">The mobile number, if any.</param>
    /// <param name="method">The identity check, if not the e-mail link.</param>
    /// <param name="order">The signing order, if any.</param>
    /// <param name="role">The role, if not signer.</param>
    /// <returns>The fields.</returns>
    public static IEnumerable<(string Name, string Value)> Recipient(int index, string name, string email, string? phone = null, string? method = null, int? order = null, string? role = null)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"recipients[{index}]");
        yield return (prefix + "[full_name]", name);
        yield return (prefix + "[email]", email);
        if (phone is not null)
        {
            yield return (prefix + "[phone]", phone);
        }

        if (method is not null)
        {
            yield return (prefix + "[auth_method]", method);
        }

        if (order is not null)
        {
            yield return (prefix + "[signing_order]", order.Value.ToString(CultureInfo.InvariantCulture));
        }

        if (role is not null)
        {
            yield return (prefix + "[role]", role);
        }
    }

    /// <summary>Posts a multipart form with the uploaded document.</summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="fields">The form fields.</param>
    /// <param name="content">The content of the document.</param>
    /// <param name="fileName">The name of the document.</param>
    /// <param name="idempotencyKey">An idempotency key, if any.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostEnvelopeAsync(this HttpClient client, IEnumerable<(string Name, string Value)> fields, string? content = Document, string fileName = "contract.pdf", string? idempotencyKey = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(fields);
        var form = new MultipartFormDataContent();
        foreach (var (name, value) in fields)
        {
            form.Add(new StringContent(value), name);
        }

        if (content is not null)
        {
            var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
            file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            form.Add(file, "file", fileName);
        }

        var request = new HttpRequestMessage(HttpMethod.Post, Root + "/envelopes") { Content = form };
        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        return client.SendAsync(request);
    }

    /// <summary>Builds the fields of an upload envelope.</summary>
    /// <param name="recipients">The fields of the recipients.</param>
    /// <param name="send">Whether the envelope is sent at once.</param>
    /// <param name="level">The tier.</param>
    /// <param name="routing">The routing, if not sequential.</param>
    /// <param name="extra">More fields.</param>
    /// <returns>The fields.</returns>
    public static IReadOnlyList<(string Name, string Value)> UploadFields(IEnumerable<(string Name, string Value)> recipients, bool send = true, string level = "FES", string? routing = null, params (string Name, string Value)[] extra)
    {
        ArgumentNullException.ThrowIfNull(recipients);
        ArgumentNullException.ThrowIfNull(extra);
        List<(string Name, string Value)> fields =
        [
            ("signable_type", "upload"),
            ("required_level", level),
            ("jurisdiction", "eIDAS"),
            ("title", "Service agreement"),
            ("send", send ? "1" : "0"),
        ];
        if (routing is not null)
        {
            fields.Add(("routing_mode", routing));
        }

        fields.AddRange(recipients);
        fields.AddRange(extra);
        return fields;
    }

    /// <summary>Creates an envelope by upload and returns its data.</summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="recipients">The fields of the recipients.</param>
    /// <param name="send">Whether the envelope is sent at once.</param>
    /// <param name="level">The tier.</param>
    /// <param name="routing">The routing, if not sequential.</param>
    /// <returns>The envelope.</returns>
    public static async Task<JsonElement> CreateEnvelopeAsync(this HttpClient client, IEnumerable<(string Name, string Value)> recipients, bool send = true, string level = "FES", string? routing = null)
    {
        using var response = await client.PostEnvelopeAsync(UploadFields(recipients, send, level, routing));
        response.EnsureSuccessStatusCode();
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    /// <summary>Builds the body of a signature with a typed name.</summary>
    /// <param name="otp">The one-time code, if any.</param>
    /// <param name="identity">The identity data, if any.</param>
    /// <returns>The body.</returns>
    public static object SignBody(string? otp = null, object? identity = null) => new
    {
        consent_terms = true,
        consent_legal = true,
        signature_method = "typed",
        signature_data = "Mario Rossi",
        otp,
        identity,
    };

    /// <summary>Signs through a signing link.</summary>
    /// <param name="client">The anonymous client.</param>
    /// <param name="token">The secret of the link.</param>
    /// <param name="body">The body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> SignAsync(this HttpClient client, string token, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Public}/{token}/sign", body ?? SignBody());
    }

    /// <summary>Builds the strokes of a handwritten signature.</summary>
    /// <param name="points">The number of points.</param>
    /// <returns>The points, one every 40 milliseconds.</returns>
    public static object[] Strokes(int points) =>
        [.. Enumerable.Range(0, points).Select(i => (object)new { x = 10 + (i * 4), y = 20 + (i % 5), pressure = 0.5, t = i * 40, stroke = i < (points / 2) ? 0 : 1 })];

    /// <summary>Builds the body of a handwritten signature.</summary>
    /// <param name="points">The number of points.</param>
    /// <returns>The body.</returns>
    public static object GraphometricBody(int points = 20) => new
    {
        strokes = Strokes(points),
        canvas = new { width = 600, height = 200 },
        device = new { name = "Test tablet", pressure_supported = true },
        consent_terms = true,
        consent_legal = true,
    };

    /// <summary>Moves the expiry of an envelope and of its links into the past.</summary>
    /// <param name="factory">The host.</param>
    /// <param name="envelopeId">The envelope.</param>
    /// <returns>A task.</returns>
    public static Task ExpireAsync(this ApiFactory factory, string envelopeId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var id = Guid.Parse(envelopeId);
        return factory.InGlobalScopeAsync(async db =>
        {
            var past = DateTime.UtcNow.AddDays(-1);
            var envelope = await db.Set<SignatureEnvelope>().IgnoreQueryFilters().SingleAsync(e => e.Id == id);
            envelope.ExpiresAt = past;
            foreach (var recipient in await db.Set<SignatureRecipient>().IgnoreQueryFilters().Where(r => r.EnvelopeId == id).ToListAsync())
            {
                recipient.TokenExpiresAt = past;
            }

            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Gets a property of a recipient of an envelope by e-mail address.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="email">The address.</param>
    /// <returns>The recipient.</returns>
    public static JsonElement RecipientOf(this JsonElement envelope, string email) =>
        envelope.GetProperty("recipients").EnumerateArray().Single(r => string.Equals(r.GetProperty("email").GetString(), email, StringComparison.Ordinal));
}
