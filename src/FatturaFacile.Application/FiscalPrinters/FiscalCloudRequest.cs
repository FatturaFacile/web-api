// <copyright file="FiscalCloudRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A call to a cloud payment provider; a form or JSON body makes it a POST, otherwise it is a GET.</summary>
/// <param name="Url">The HTTPS address.</param>
/// <param name="BearerToken">The secret key of the provider.</param>
/// <param name="Form">The form body.</param>
/// <param name="Json">The JSON body.</param>
/// <param name="IsPost">Whether a call without a body is a POST.</param>
public sealed record FiscalCloudRequest(Uri Url, string BearerToken, IReadOnlyDictionary<string, string>? Form = null, string? Json = null, bool IsPost = false);
