// <copyright file="CreateInstrumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Registers an instrument.</summary>
public sealed record CreateInstrumentCommand : InstrumentFields, ICommand<InstrumentDto>, ITransactionalRequest;
