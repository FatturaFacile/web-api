// <copyright file="DeleteIntercompanyPeriodRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Removes a fixed rate.
/// </summary>
/// <param name="Id">The rate.</param>
public sealed record DeleteIntercompanyPeriodRateCommand(Guid Id) : IRequest;
