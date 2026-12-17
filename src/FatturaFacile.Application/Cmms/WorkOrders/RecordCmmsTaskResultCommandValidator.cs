// <copyright file="RecordCmmsTaskResultCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="RecordCmmsTaskResultCommand"/>.</summary>
public sealed class RecordCmmsTaskResultCommandValidator : AbstractValidator<RecordCmmsTaskResultCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordCmmsTaskResultCommandValidator"/> class.</summary>
    public RecordCmmsTaskResultCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "result_text", command.ResultText, Presence.Optional, CmmsWorkOrderRules.TextLimit);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, CmmsWorkOrderRules.TextLimit);
        });
    }
}
