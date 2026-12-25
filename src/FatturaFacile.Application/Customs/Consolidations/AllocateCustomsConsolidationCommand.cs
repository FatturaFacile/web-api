// <copyright file="AllocateCustomsConsolidationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Shares the freight of a consolidation among its dossiers by weight, as direct costs.</summary>
/// <param name="Id">The consolidation.</param>
public sealed record AllocateCustomsConsolidationCommand(Guid Id) : ICommand<IReadOnlyList<CustomsConsolidationShareDto>>, ITransactionalRequest;
