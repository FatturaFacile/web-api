// <copyright file="InstallDefaultCrmStagesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Installs the default stages the tenant lacks.</summary>
public sealed record InstallDefaultCrmStagesCommand : ICommand<CrmStageInstallDto>, ITransactionalRequest;
