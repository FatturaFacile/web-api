// <copyright file="IdentityTokenMinter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>Signs tokens with a key of its own and publishes the public half as a key set.</summary>
public sealed class IdentityTokenMinter : IDisposable
{
    private readonly RSA _rsa = RSA.Create(2048);

    private readonly string _keyId = Guid.NewGuid().ToString("N");

    /// <summary>Gets the key set document with the public key.</summary>
    public string KeySet
    {
        get
        {
            var key = _rsa.ExportParameters(includePrivateParameters: false);
            return JsonSerializer.Serialize(new
            {
                keys = new[]
                {
                    new { kty = "RSA", use = "sig", kid = _keyId, n = Base64UrlEncoder.Encode(key.Modulus), e = Base64UrlEncoder.Encode(key.Exponent) },
                },
            });
        }
    }

    /// <summary>Signs a token that expires in ten minutes.</summary>
    /// <param name="issuer">The issuer.</param>
    /// <param name="audience">The audience.</param>
    /// <param name="claims">The claims.</param>
    /// <returns>The compact token.</returns>
    public string Sign(string issuer, string audience, IDictionary<string, object> claims) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            Claims = claims,
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(
                new RsaSecurityKey(_rsa) { KeyId = _keyId, CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = false } },
                SecurityAlgorithms.RsaSha256),
        });

    /// <inheritdoc/>
    public void Dispose() => _rsa.Dispose();
}
