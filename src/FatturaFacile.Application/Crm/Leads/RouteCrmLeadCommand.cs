// <copyright file="RouteCrmLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Assigns a lead with the routing rules.</summary>
/// <param name="Id">The lead.</param>
public sealed record RouteCrmLeadCommand(Guid Id) : ICommand<CrmLeadRoutedDto>;
