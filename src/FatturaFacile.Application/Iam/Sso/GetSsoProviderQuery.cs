// <copyright file="GetSsoProviderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Reads the single sign-on provider of the current tenant; the answer is <see langword="null"/> when none is configured.
/// </summary>
public sealed record GetSsoProviderQuery : IQuery<SsoProviderDto?>;
