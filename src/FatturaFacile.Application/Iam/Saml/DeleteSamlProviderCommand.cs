// <copyright file="DeleteSamlProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Removes the SAML provider of the current tenant.
/// </summary>
public sealed record DeleteSamlProviderCommand : ICommand<bool>, ITransactionalRequest;
