// <copyright file="DeletePerDiemRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Deletes a row of the per-diem rate table (soft delete).</summary>
/// <param name="Id">The rate.</param>
public sealed record DeletePerDiemRateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
