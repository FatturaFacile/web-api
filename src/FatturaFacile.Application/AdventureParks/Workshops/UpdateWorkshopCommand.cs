// <copyright file="UpdateWorkshopCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Changes a workshop; a standard one gets the own copy of the company.
/// </summary>
public sealed record UpdateWorkshopCommand : WorkshopFields, ICommand<WorkshopDto>, ITransactionalRequest
{
    /// <summary>Gets the workshop.</summary>
    public Guid Id { get; init; }
}
