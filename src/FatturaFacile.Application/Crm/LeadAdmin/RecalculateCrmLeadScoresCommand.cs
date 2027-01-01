// <copyright file="RecalculateCrmLeadScoresCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Scores the open leads again.</summary>
public sealed record RecalculateCrmLeadScoresCommand : ICommand<CrmRecalculatedDto>
{
    /// <summary>Gets the only lead to score.</summary>
    public Guid? LeadId { get; init; }
}
