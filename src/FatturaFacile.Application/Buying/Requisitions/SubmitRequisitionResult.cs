// <copyright file="SubmitRequisitionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The outcome of a submission.
/// </summary>
/// <param name="Requisition">The requisition after the submission.</param>
/// <param name="BudgetBlocked">Whether a hard budget block stopped the submission.</param>
public sealed record SubmitRequisitionResult(RequisitionDto Requisition, bool BudgetBlocked);
