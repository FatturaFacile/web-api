// <copyright file="StopCmmsTimerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Stops the labour timer of the current user.</summary>
/// <param name="Id">The work order.</param>
public sealed record StopCmmsTimerCommand(Guid Id) : ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest;
