// <copyright file="GenerateF24FileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Generates and stores the telematic file of a clean delegation.</summary>
/// <param name="Id">The delegation.</param>
public sealed record GenerateF24FileCommand(Guid Id) : ICommand<F24DelegationDto>, ITransactionalRequest;
