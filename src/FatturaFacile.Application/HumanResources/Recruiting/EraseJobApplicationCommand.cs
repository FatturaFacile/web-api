// <copyright file="EraseJobApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Erases a job application with its history and its interview notes, at once (a withdrawn consent or a request for erasure).</summary>
/// <param name="Id">The application.</param>
public sealed record EraseJobApplicationCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
