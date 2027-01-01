// <copyright file="RescoreCrmLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Scores a lead again.</summary>
/// <param name="Id">The lead.</param>
public sealed record RescoreCrmLeadCommand(Guid Id) : ICommand<CrmLeadDto>;
