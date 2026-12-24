// <copyright file="SaveCustomsDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Customs;

/// <summary>Validates <see cref="SaveCustomsDeclarationCommand"/>; sizes come from the e-dec schema v4.0.</summary>
public sealed partial class SaveCustomsDeclarationCommandValidator : AbstractValidator<SaveCustomsDeclarationCommand>
{
    private const int MaxLines = 999;
    private const int MaxListed = 99;

    private static readonly string[] Languages = ["de", "fr", "it", "en"];

    /// <summary>Initializes a new instance of the <see cref="SaveCustomsDeclarationCommandValidator"/> class.</summary>
    public SaveCustomsDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    [GeneratedRegex("""^[^/:"?*|\\]*$""", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TraderNumberPattern { get; }

    private static void Validate(SaveCustomsDeclarationCommand command, ValidationContext<SaveCustomsDeclarationCommand> context)
    {
        if (command.Id is null)
        {
            if (!command.DeclarationType.HasValue)
            {
                CustomsChecks.Required(context, "declaration_type");
            }

            CustomsChecks.OneOf(context, "declaration_type", command.DeclarationType, CustomsDeclarationTypes.All);
        }
        else if (command.DeclarationType.Value is not null)
        {
            context.AddFailure("declaration_type", "The declaration type field is prohibited.");
        }

        ValidateHeader(command, context);
        ValidateTransit(command, context);
        ValidateItems(command, context);
    }

    private static void ValidateHeader(SaveCustomsDeclarationCommand command, ValidationContext<SaveCustomsDeclarationCommand> context)
    {
        CustomsChecks.Text(context, "trader_declaration_number", command.TraderDeclarationNumber, 22, notNull: true);
        if (command.TraderDeclarationNumber.Value is { } number && !TraderNumberPattern.IsMatch(number))
        {
            context.AddFailure("trader_declaration_number", "The trader declaration number field format is invalid.");
        }

        CustomsChecks.Text(context, "trader_reference", command.TraderReference, 35);
        CustomsChecks.Range(context, "clearance_location", command.ClearanceLocation.Value, 0, 9);
        CustomsChecks.Range(context, "declaration_time", command.DeclarationTime.Value, 0, 99);
        CustomsChecks.Range(context, "declaration_kind", command.DeclarationKind.Value, 0, 99);
        CustomsChecks.OneOf(context, "language", command.Language, Languages);
        CustomsChecks.Text(context, "customs_office_number", command.CustomsOfficeNumber, 8);
        CustomsChecks.Country(context, "dispatch_country", command.DispatchCountry.Value);
        CustomsChecks.Country(context, "destination_country", command.DestinationCountry.Value);
        CustomsChecks.Range(context, "transport_mode", command.TransportMode.Value, 0, 99);
        CustomsChecks.Range(context, "transportation_type", command.TransportationType.Value, 0, 99);
        CustomsChecks.Country(context, "transportation_country", command.TransportationCountry.Value);
        CustomsChecks.Text(context, "transportation_number", command.TransportationNumber, 27);
        if (command.TransportInContainer is { HasValue: true, Value: null })
        {
            CustomsChecks.Required(context, "transport_in_container");
        }

        if (command.ContainerNumbers.Value is { } containers
            && (containers.Count > MaxListed || containers.Any(c => c.Length is < 1 or > 17)))
        {
            context.AddFailure("container_numbers", "The container numbers field takes at most 99 numbers of 1 to 17 characters.");
        }

        CustomsChecks.OneOf(context, "incoterms", command.Incoterms, Incoterms.All, notNull: false);
        CustomsChecks.Range(context, "invoice_currency_type", command.InvoiceCurrencyType.Value, 0, 99);
    }

    private static void ValidateTransit(SaveCustomsDeclarationCommand command, ValidationContext<SaveCustomsDeclarationCommand> context)
    {
        CustomsChecks.OneOf(context, "customs_regime", command.CustomsRegime, CustomsRegimes.All);
        CustomsChecks.OneOf(context, "transit_document_type", command.TransitDocumentType, CustomsTransitDocumentTypes.All);
        CustomsChecks.Text(context, "transit_guarantee_reference", command.TransitGuaranteeReference, 35);
        CustomsChecks.Text(context, "transit_departure_office", command.TransitDepartureOffice, 8);
        CustomsChecks.Text(context, "transit_destination_office", command.TransitDestinationOffice, 8);
        CustomsChecks.Text(context, "border_crossing", command.BorderCrossing, 60);
    }

    private static void ValidateItems(SaveCustomsDeclarationCommand command, ValidationContext<SaveCustomsDeclarationCommand> context)
    {
        if (!command.Items.HasValue)
        {
            return;
        }

        if (command.Items.Value is not { } items)
        {
            context.AddFailure("items", "The items field must be an array.");
            return;
        }

        if (items.Count > MaxLines)
        {
            context.AddFailure("items", "The items field must not have more than 999 items.");
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            ValidateItem(context, items[index], string.Create(CultureInfo.InvariantCulture, $"items.{index}."));
        }
    }

    private static void ValidateItem(ValidationContext<SaveCustomsDeclarationCommand> context, CustomsDeclarationItemInput item, string prefix)
    {
        Needed(context, prefix + "description", item.Description, 280);
        Needed(context, prefix + "commodity_code", item.CommodityCode, 10);
        Optional(context, prefix + "trader_item_id", item.TraderItemId, 16);
        Optional(context, prefix + "packaging_type", item.PackagingType, 3);
        Optional(context, prefix + "packaging_reference", item.PackagingReference, 42);
        CustomsChecks.Range(context, prefix + "statistical_code", item.StatisticalCode, 0, 999);
        CustomsChecks.Range(context, prefix + "gross_mass", item.GrossMass, 0, 999_999_999.999m);
        CustomsChecks.Range(context, prefix + "net_mass", item.NetMass, 0, 999_999_999.999m);
        CustomsChecks.Range(context, prefix + "additional_unit", item.AdditionalUnit, 0, 999_999_999.9m);
        CustomsChecks.Range(context, prefix + "permit_obligation", item.PermitObligation, 0, 9);
        CustomsChecks.Range(context, prefix + "non_customs_law_obligation", item.NonCustomsLawObligation, 0, 9);
        CustomsChecks.Range(context, prefix + "customs_clearance_type", item.CustomsClearanceType, 0, 99);
        CustomsChecks.Range(context, prefix + "commercial_good", item.CommercialGood, 1, 2);
        CustomsChecks.Range(context, prefix + "statistical_value", item.StatisticalValue, 0, 9_999_999_999m);
        CustomsChecks.Range(context, prefix + "vat_value", item.VatValue, 0, 9_999_999_999m);
        CustomsChecks.Range(context, prefix + "vat_code", item.VatCode, 0, 99);
        CustomsChecks.Range(context, prefix + "duty_rate", item.DutyRate, 0, 9_999_999.99m);
        CustomsChecks.Range(context, prefix + "package_quantity", item.PackageQuantity, 0, 99_999);
        CustomsChecks.Country(context, prefix + "origin_country", item.OriginCountry);
        ValidateDocuments(context, item.ProducedDocuments, prefix + "produced_documents");
    }

    private static void ValidateDocuments(ValidationContext<SaveCustomsDeclarationCommand> context, IReadOnlyList<CustomsProducedDocument>? documents, string field)
    {
        if (documents is null)
        {
            return;
        }

        if (documents.Count > MaxListed)
        {
            context.AddFailure(field, "The produced documents field must not have more than 99 items.");
            return;
        }

        for (var index = 0; index < documents.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"{field}.{index}.");
            Needed(context, prefix + "document_type", documents[index].DocumentType, 4);
            Optional(context, prefix + "reference", documents[index].Reference, 35);
            if (documents[index].IssueDate is { } date && !DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                context.AddFailure(prefix + "issue_date", "The issue date field must match the format yyyy-MM-dd.");
            }
        }
    }

    private static void Needed(ValidationContext<SaveCustomsDeclarationCommand> context, string field, string? value, int max)
    {
        if (string.IsNullOrEmpty(value))
        {
            CustomsChecks.Required(context, field);
            return;
        }

        Optional(context, field, value, max);
    }

    private static void Optional(ValidationContext<SaveCustomsDeclarationCommand> context, string field, string? value, int max) =>
        CustomsChecks.Text(context, field, new Optional<string?>(value), max);
}
