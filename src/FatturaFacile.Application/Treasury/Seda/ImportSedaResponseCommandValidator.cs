// <copyright file="ImportSedaResponseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>The rules of a SEDA answer.</summary>
public sealed class ImportSedaResponseCommandValidator : AbstractValidator<ImportSedaResponseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportSedaResponseCommandValidator"/> class.</summary>
    public ImportSedaResponseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Optional, 8);
            if (command.File is { } file)
            {
                TreasuryUploadRules.Check(failures, "file", file, "xml", "txt");
                return;
            }

            if (command.MessageId.Value is null)
            {
                ContractRules.Add(failures, "file", "The file field is required when message id is not present.");
                ContractRules.Add(failures, "message_id", "The message id field is required when file is not present.");
                return;
            }

            if (command.Accepted.Value is null)
            {
                ContractRules.Add(failures, "accepted", "The accepted field is required when message id is present.");
            }
        });
    }
}
