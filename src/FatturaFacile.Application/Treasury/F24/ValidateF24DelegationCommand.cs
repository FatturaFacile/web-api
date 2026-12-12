// <copyright file="ValidateF24DelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Checks a delegation and marks it validated when clean.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="Format">"entratel" adds the checks of the telematic channel.</param>
public sealed record ValidateF24DelegationCommand(Guid Id, string? Format) : ICommand<F24ValidationDto>, ITransactionalRequest;
