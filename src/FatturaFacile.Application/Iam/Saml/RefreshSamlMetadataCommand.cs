// <copyright file="RefreshSamlMetadataCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Downloads the metadata of the identity provider again and replaces its endpoints and certificates.
/// </summary>
public sealed record RefreshSamlMetadataCommand : ICommand<SamlProviderDto>, ITransactionalRequest;
