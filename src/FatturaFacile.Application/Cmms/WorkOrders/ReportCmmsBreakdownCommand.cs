// <copyright file="ReportCmmsBreakdownCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Reports a breakdown: a corrective work order with the failure stamp.</summary>
public sealed record ReportCmmsBreakdownCommand : CmmsWorkOrderFields, ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest;
