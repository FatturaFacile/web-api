// <copyright file="UpdateInstrumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Changes the master data, tolerance or interval of an instrument.</summary>
public sealed record UpdateInstrumentCommand : InstrumentFields, ICommand<InstrumentDto>, ITransactionalRequest
{
    /// <summary>Gets the instrument.</summary>
    public Guid Id { get; init; }
}
