// <copyright file="ReverseAllocationRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Reverses a posted run with mirror postings.</summary>
/// <param name="Id">The run.</param>
public sealed record ReverseAllocationRunCommand(Guid Id) : ICommand<AllocationRunDto>, ITransactionalRequest;
