// <copyright file="CreateRpSkillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Creates a skill.</summary>
public sealed record CreateRpSkillCommand : RpSkillFields, ICommand<RpSkillDto>, ITransactionalRequest;
