// <copyright file="InstallCrmCatalogCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Installs the standard sales catalog.</summary>
public sealed record InstallCrmCatalogCommand : ICommand<CrmCatalogResult>, ITransactionalRequest;
