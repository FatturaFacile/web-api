// <copyright file="ExportF24EntratelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Exports a delegation as the Entratel flow.</summary>
/// <param name="Id">The delegation.</param>
public sealed record ExportF24EntratelCommand(Guid Id) : ICommand<F24DelegationDto>, ITransactionalRequest;
