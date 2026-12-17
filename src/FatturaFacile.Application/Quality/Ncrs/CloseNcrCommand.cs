// <copyright file="CloseNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Closes a dispositioned NCR.</summary>
/// <param name="Id">The NCR.</param>
public sealed record CloseNcrCommand(Guid Id) : ICommand<NcrDto>, ITransactionalRequest;
