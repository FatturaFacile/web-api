// <copyright file="DeleteSsoProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Removes the single sign-on provider of the current tenant.
/// </summary>
public sealed record DeleteSsoProviderCommand : ICommand<bool>, ITransactionalRequest;
