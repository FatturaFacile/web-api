// <copyright file="CreatePerDiemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Adds a per-diem allowance to a draft or rejected expense report.</summary>
/// <param name="ReportId">The report.</param>
/// <param name="Trip">The trip the allowance is for.</param>
public sealed record CreatePerDiemCommand(Guid ReportId, PreviewPerDiemQuery Trip) : ICommand<ExpenseClaimPerDiemDto>, ITransactionalRequest;
