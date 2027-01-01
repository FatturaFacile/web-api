// <copyright file="OrderApprovedRequisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Turns a requisition approved on the "procurement/requisitions" routes into draft purchase orders (Laravel
/// "AutoGeneratePoOnRequisitionApprovedListener"). It is sent after the approval was saved, so a refused order leaves the
/// requisition approved.
/// </summary>
/// <param name="Id">The requisition.</param>
public sealed record OrderApprovedRequisitionCommand(Guid Id) : ICommand<RequisitionDto?>;
