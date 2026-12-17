// <copyright file="StartCmmsTimerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Starts the labour timer of the current user.</summary>
/// <param name="Id">The work order.</param>
public sealed record StartCmmsTimerCommand(Guid Id) : ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest;
