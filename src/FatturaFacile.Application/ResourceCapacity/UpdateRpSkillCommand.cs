// <copyright file="UpdateRpSkillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Changes a skill.</summary>
public sealed record UpdateRpSkillCommand : RpSkillFields, ICommand<RpSkillDto>, ITransactionalRequest
{
    /// <summary>Gets the skill.</summary>
    public Guid Id { get; init; }
}
