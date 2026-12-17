// <copyright file="ReplyComplaintCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Validates <see cref="ReplyComplaintCommand"/>.</summary>
public sealed class ReplyComplaintCommandValidator : AbstractValidator<ReplyComplaintCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReplyComplaintCommandValidator"/> class.</summary>
    public ReplyComplaintCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reply_text", command.ReplyText, Presence.Required, 8000));
    }
}
