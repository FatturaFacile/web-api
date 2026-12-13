// <copyright file="RequestSedaAlignmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>The rules of a SEDA request.</summary>
public sealed class RequestSedaAlignmentCommandValidator : AbstractValidator<RequestSedaAlignmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestSedaAlignmentCommandValidator"/> class.</summary>
    public RequestSedaAlignmentCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "type", command.Type, Presence.Required, SedaMessageTypes.Requests);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 105);
        });
    }
}
