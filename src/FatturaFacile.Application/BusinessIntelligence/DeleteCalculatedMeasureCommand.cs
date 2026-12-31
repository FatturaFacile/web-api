// <copyright file="DeleteCalculatedMeasureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Deletes a calculated measure.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteCalculatedMeasureCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
