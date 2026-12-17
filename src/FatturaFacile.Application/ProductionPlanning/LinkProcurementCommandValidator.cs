// <copyright file="LinkProcurementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Validates <see cref="LinkProcurementCommand"/>.</summary>
public sealed class LinkProcurementCommandValidator : AbstractValidator<LinkProcurementCommand>
{
    private static readonly string[] DocumentTypes = ["purchase_requisition", "purchase_order"];

    /// <summary>Initializes a new instance of the <see cref="LinkProcurementCommandValidator"/> class.</summary>
    public LinkProcurementCommandValidator()
    {
        this.Check(Fields);
    }

    private static void Fields(LinkProcurementCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.OneOf(failures, "procurement_document_type", command.ProcurementDocumentType, Presence.Required, DocumentTypes);
        _ = ContractRules.Filled(failures, "procurement_document_id", command.ProcurementDocumentId, Presence.Required);
    }
}
