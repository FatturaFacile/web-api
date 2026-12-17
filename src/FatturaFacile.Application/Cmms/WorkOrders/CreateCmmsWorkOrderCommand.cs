// <copyright file="CreateCmmsWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Creates a work order.</summary>
public sealed record CreateCmmsWorkOrderCommand : CmmsWorkOrderFields, ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest;
