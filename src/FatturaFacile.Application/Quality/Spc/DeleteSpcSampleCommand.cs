// <copyright file="DeleteSpcSampleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Deletes a sample entered by mistake.</summary>
/// <param name="Id">The sample.</param>
public sealed record DeleteSpcSampleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
