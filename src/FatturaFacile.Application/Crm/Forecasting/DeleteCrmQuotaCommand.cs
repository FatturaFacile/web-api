// <copyright file="DeleteCrmQuotaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Deletes a quota.</summary>
/// <param name="Id">The quota.</param>
public sealed record DeleteCrmQuotaCommand(Guid Id) : ICommand<Unit>;
