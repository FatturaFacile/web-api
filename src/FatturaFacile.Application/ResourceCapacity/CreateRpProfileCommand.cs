// <copyright file="CreateRpProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Records the proficiency of an employee in a skill; the profile of the pair is updated when it exists.</summary>
public sealed record CreateRpProfileCommand : RpProfileFields, ICommand<RpProfileDto>, ITransactionalRequest;
