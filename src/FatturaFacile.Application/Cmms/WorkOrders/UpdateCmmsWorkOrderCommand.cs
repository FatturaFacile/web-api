// <copyright file="UpdateCmmsWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Changes a work order that is not completed.</summary>
public sealed record UpdateCmmsWorkOrderCommand : CmmsWorkOrderFields, ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }
}
