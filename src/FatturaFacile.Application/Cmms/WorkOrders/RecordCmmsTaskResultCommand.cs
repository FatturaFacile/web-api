// <copyright file="RecordCmmsTaskResultCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Records the result of a checklist step.</summary>
public sealed record RecordCmmsTaskResultCommand : ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the step.</summary>
    public Guid TaskId { get; init; }

    /// <summary>Gets the outcome of a check.</summary>
    public Optional<bool?> ResultBoolean { get; init; }

    /// <summary>Gets the measured value.</summary>
    public Optional<decimal?> ResultValue { get; init; }

    /// <summary>Gets the written answer.</summary>
    public Optional<string?> ResultText { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Notes { get; init; }
}
