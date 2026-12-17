// <copyright file="DeleteSpcCharacteristicCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Deletes an SPC characteristic.</summary>
/// <param name="Id">The characteristic.</param>
public sealed record DeleteSpcCharacteristicCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
