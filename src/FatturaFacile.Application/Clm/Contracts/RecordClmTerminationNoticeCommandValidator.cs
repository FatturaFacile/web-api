// <copyright file="RecordClmTerminationNoticeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FluentValidation;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="RecordClmTerminationNoticeCommand"/> (Laravel "RecordClmTerminationNoticeRequest").
/// </summary>
public sealed class RecordClmTerminationNoticeCommandValidator : AbstractValidator<RecordClmTerminationNoticeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordClmTerminationNoticeCommandValidator"/> class.
    /// </summary>
    public RecordClmTerminationNoticeCommandValidator()
    {
        _ = RuleFor(c => c.NoticeSentDate).NotNull();
        _ = RuleFor(c => c.NoticeMethod).NotEmpty().Must(method => method is null || ClmNoticeMethods.All.Contains(method, StringComparer.Ordinal))
            .WithMessage("The selected notice method is invalid.");
        _ = RuleFor(c => c.ProtocolReference).MaximumLength(ClmContractAgreement.ProtocolMaxLength);
    }
}
