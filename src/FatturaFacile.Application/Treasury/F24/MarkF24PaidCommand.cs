// <copyright file="MarkF24PaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Marks a generated delegation as paid.</summary>
/// <param name="Id">The delegation.</param>
public sealed record MarkF24PaidCommand(Guid Id) : ICommand<F24DelegationDto>, ITransactionalRequest;
