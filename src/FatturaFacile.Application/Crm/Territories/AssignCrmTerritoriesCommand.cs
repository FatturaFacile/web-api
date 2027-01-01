// <copyright file="AssignCrmTerritoriesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Places every account in the first territory it matches.</summary>
public sealed record AssignCrmTerritoriesCommand : ICommand<CrmTerritoryAssignmentDto>, ITransactionalRequest;
