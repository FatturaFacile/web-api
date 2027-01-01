// <copyright file="CompleteCrmActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Completes an activity.</summary>
public sealed record CompleteCrmActivityCommand : ICommand<CrmActivityDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string? Outcome { get; init; }
}
