// <copyright file="GenerateCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>Validates <see cref="GenerateCertificateCommand"/>.</summary>
public sealed class GenerateCertificateCommandValidator : AbstractValidator<GenerateCertificateCommand>
{
    private static readonly string[] Types = ["2.1", "3.1"];

    private static readonly string[] Locales = ["it", "it-IT", "it-CH", "de", "de-CH", "fr", "fr-CH", "en"];

    /// <summary>Initializes a new instance of the <see cref="GenerateCertificateCommandValidator"/> class.</summary>
    /// <param name="notes">The delivery notes.</param>
    public GenerateCertificateCommandValidator(IRepository<DeliveryNote> notes)
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "certificate_type", command.CertificateType, Presence.Optional, Types);
            ContractRules.OneOf(failures, "locale", command.Locale, Presence.Required, Locales);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.DeliveryNoteId.Value is { } id && await notes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is null)
            {
                ContractRules.Add(failures, "delivery_note_id", "The selected delivery note id is invalid.");
            }
        });
    }
}
