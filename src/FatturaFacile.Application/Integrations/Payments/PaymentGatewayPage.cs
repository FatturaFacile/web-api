// <copyright file="PaymentGatewayPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The page opened by a provider.</summary>
/// <param name="Reference">The reference at the provider, which its confirmations repeat.</param>
/// <param name="Url">The address of the page.</param>
[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "Stored as the provider returned it.")]
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Stored as the provider returned it.")]
public sealed record PaymentGatewayPage(string Reference, string Url);
