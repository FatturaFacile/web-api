// <copyright file="QualifyCrmLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Qualifies a lead.</summary>
/// <param name="Id">The id.</param>
public sealed record QualifyCrmLeadCommand(Guid Id) : ICommand<CrmLeadDto>, ITransactionalRequest;
