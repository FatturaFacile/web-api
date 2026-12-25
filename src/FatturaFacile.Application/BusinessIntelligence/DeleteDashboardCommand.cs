// <copyright file="DeleteDashboardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Deletes a dashboard with its widgets and shares.</summary>
/// <param name="Id">The dashboard.</param>
public sealed record DeleteDashboardCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
