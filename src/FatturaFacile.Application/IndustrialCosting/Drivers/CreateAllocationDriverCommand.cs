// <copyright file="CreateAllocationDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Creates an allocation driver.</summary>
public sealed record CreateAllocationDriverCommand : AllocationDriverFields, ICommand<AllocationDriverDto>, ITransactionalRequest;
