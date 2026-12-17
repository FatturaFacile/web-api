// <copyright file="DeleteCmmsPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Deletes a maintenance plan without open work order.</summary>
/// <param name="Id">The plan.</param>
public sealed record DeleteCmmsPlanCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
