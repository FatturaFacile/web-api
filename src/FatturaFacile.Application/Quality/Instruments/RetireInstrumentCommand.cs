// <copyright file="RetireInstrumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Takes an instrument out of service.</summary>
/// <param name="Id">The instrument.</param>
public sealed record RetireInstrumentCommand(Guid Id) : ICommand<InstrumentDto>, ITransactionalRequest;
