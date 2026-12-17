// <copyright file="DeleteCmmsSparePartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Removes a spare part from an asset.</summary>
/// <param name="Id">The spare part.</param>
public sealed record DeleteCmmsSparePartCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
