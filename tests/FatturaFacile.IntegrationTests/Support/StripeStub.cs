// <copyright file="StripeStub.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The Stripe API as a stub: records what would have been sent and answers without any network.</summary>
public sealed class StripeStub : HttpMessageHandler
{
    /// <summary>Gets the recorded forms.</summary>
    public IList<string> Forms { get; } = [];

    /// <summary>Gets or sets a value indicating whether the stub refuses.</summary>
    public bool Refuse { get; set; }

    /// <summary>Gets or sets the session identifier returned.</summary>
    public string SessionId { get; set; } = "cs_test_1";

    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AnswerAsync(request, cancellationToken);
    }

    private async Task<HttpResponseMessage> AnswerAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Forms.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
        var body = Refuse
            ? /*lang=json,strict*/ "{\"error\":{\"code\":\"api_key_invalid\"}}"
            : "{\"id\":\"" + SessionId + "\",\"url\":\"https://checkout.stripe.com/c/pay/" + SessionId + "\"}";
        return new HttpResponseMessage(Refuse ? HttpStatusCode.Unauthorized : HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }
}
