// <copyright file="AttachCustomsConsolidationDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Puts a dossier on a consolidation.</summary>
/// <param name="Id">The consolidation.</param>
/// <param name="DossierId">The dossier.</param>
public sealed record AttachCustomsConsolidationDossierCommand(Guid Id, Guid DossierId) : ICommand<CustomsDossierDto>, ITransactionalRequest;
