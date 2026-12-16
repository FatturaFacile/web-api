// <copyright file="CreateActivityPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Creates an activity pool.</summary>
public sealed record CreateActivityPoolCommand : ActivityPoolFields, ICommand<ActivityPoolDto>, ITransactionalRequest;
