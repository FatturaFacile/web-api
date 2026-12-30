// <copyright file="IntegrationsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Integrations;

/// <summary>The errors of the integrations.</summary>
public static class IntegrationsErrors
{
    /// <summary>The key does not exist in the tenant.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ApiKeyNotFound() => new("api_key_not_found", "API key not found.", parameters: null);

    /// <summary>The document does not exist in the tenant.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DocumentNotFound() => new("public_invoice_not_found", "Document not found.", parameters: null);
}
