// <copyright file="GetSamlProviderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Reads the SAML provider of the current tenant; the answer is <see langword="null"/> when none is configured.
/// </summary>
public sealed record GetSamlProviderQuery : IQuery<SamlProviderDto?>;
