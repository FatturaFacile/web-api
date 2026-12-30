// <copyright file="IssueCustomsCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Validates <see cref="IssueCustomsCertificateCommand"/>.</summary>
public sealed class IssueCustomsCertificateCommandValidator : AbstractValidator<IssueCustomsCertificateCommand>
{
    private const int MaxLines = 500;
    private const decimal HighestWeight = 999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="IssueCustomsCertificateCommandValidator"/> class.</summary>
    public IssueCustomsCertificateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.InvoiceId.Value is null)
            {
                CustomsChecks.Required(context, "invoice_id");
            }

            if (string.IsNullOrWhiteSpace(command.CertificateType.Value))
            {
                CustomsChecks.Required(context, "certificate_type");
            }
            else
            {
                CustomsChecks.OneOf(context, "certificate_type", command.CertificateType, CustomsOriginCertificateTypes.All);
            }

            if (string.IsNullOrWhiteSpace(command.IssuingAuthority.Value))
            {
                CustomsChecks.Required(context, "issuing_authority");
            }

            CustomsChecks.Text(context, "certificate_number", command.CertificateNumber, 40);
            CustomsChecks.Text(context, "issuing_authority", command.IssuingAuthority, 160);
            CustomsChecks.Text(context, "issuing_place", command.IssuingPlace, 120);
            CustomsChecks.Text(context, "transport_details", command.TransportDetails, 2000);
            CustomsChecks.Text(context, "remarks", command.Remarks, 2000);
            Lines(context, command.Lines.Value ?? []);
        });
    }

    private static void Lines(ValidationContext<IssueCustomsCertificateCommand> context, IReadOnlyList<CustomsCertificateLineInput> stated)
    {
        if (stated.Count > MaxLines)
        {
            context.AddFailure("lines", string.Create(CultureInfo.InvariantCulture, $"The lines field must not have more than {MaxLines} items."));
            return;
        }

        var seen = new HashSet<Guid>();
        for (var index = 0; index < stated.Count; index++)
        {
            var line = stated[index];
            var key = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
            if (line.InvoiceItemId is not { } item)
            {
                CustomsChecks.Required(context, key + "invoice_item_id");
            }
            else if (!seen.Add(item))
            {
                context.AddFailure(key + "invoice_item_id", "The invoice item id field has a duplicate value.");
            }

            CustomsChecks.Text(context, key + "hs_code", new Optional<string?>(line.HsCode), 12);
            CustomsChecks.Text(context, key + "origin_criterion_detail", new Optional<string?>(line.OriginCriterionDetail), 120);
            if (line.OriginCriterion is not null)
            {
                CustomsChecks.OneOf(context, key + "origin_criterion", new Optional<string?>(line.OriginCriterion), CustomsOriginCriteria.All);
            }

            CustomsChecks.Range(context, key + "gross_weight_kg", line.GrossWeightKg, 0, HighestWeight);
        }
    }
}
