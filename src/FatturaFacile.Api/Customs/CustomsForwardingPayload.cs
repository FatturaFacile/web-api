// <copyright file="CustomsForwardingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Customs.Consolidations;
using FatturaFacile.Application.Customs.OriginCertificates;
using FatturaFacile.Application.Customs.Quotes;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Customs;

/// <summary>Reads the bodies of the requests of the quotes, consolidations and origin certificates.</summary>
public static class CustomsForwardingPayload
{
    /// <summary>Reads the body of <see cref="CreateCustomsGridQuoteCommand"/>.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomsGridQuoteCommand> GridQuoteAsync(Guid dossierId, JsonElement body, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCustomsGridQuoteCommand { DossierId = dossierId, TariffGridId = reader.ReadGuid(body, "tariff_grid_id") };
        return reader.EnsureTypesAsync(command, new InlineValidator<CreateCustomsGridQuoteCommand>(), cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateCustomsSpotQuoteCommand"/>.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomsSpotQuoteCommand> SpotQuoteAsync(Guid dossierId, JsonElement body, IValidator<CreateCustomsSpotQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCustomsSpotQuoteCommand
        {
            DossierId = dossierId,
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            Lines = Lines(reader.ReadArray(body, "lines"), (line, index) =>
            {
                var key = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
                return new CustomsQuoteLineInput(
                    reader.ReadString(line, "description", key + "description").Value,
                    reader.ReadDecimal(line, "quantity", key + "quantity").Value,
                    reader.ReadDecimal(line, "unit_price", key + "unit_price").Value);
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SetCustomsQuoteStatusCommand"/>.</summary>
    /// <param name="id">The quote.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetCustomsQuoteStatusCommand> QuoteStatusAsync(Guid id, JsonElement body, IValidator<SetCustomsQuoteStatusCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetCustomsQuoteStatusCommand { Id = id, Status = reader.ReadString(body, "status") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateCustomsConsolidationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomsConsolidationCommand> ConsolidationAsync(JsonElement body, IValidator<CreateCustomsConsolidationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCustomsConsolidationCommand
        {
            Reference = reader.ReadString(body, "reference"),
            CarrierName = reader.ReadString(body, "carrier_name"),
            DepartureOn = reader.ReadDateOnly(body, "departure_on"),
            FreightCost = reader.ReadDecimal(body, "freight_cost"),
            Currency = reader.ReadString(body, "currency"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="IssueCustomsCertificateCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<IssueCustomsCertificateCommand> CertificateAsync(JsonElement body, IValidator<IssueCustomsCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IssueCustomsCertificateCommand
        {
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            CertificateType = reader.ReadString(body, "certificate_type"),
            DeclarationId = reader.ReadGuid(body, "declaration_id"),
            CertificateNumber = reader.ReadString(body, "certificate_number"),
            IssuingAuthority = reader.ReadString(body, "issuing_authority"),
            IssuingPlace = reader.ReadString(body, "issuing_place"),
            IssuedOn = reader.ReadDateOnly(body, "issued_on"),
            TransportDetails = reader.ReadString(body, "transport_details"),
            Remarks = reader.ReadString(body, "remarks"),
            Lines = Lines(reader.ReadArray(body, "lines"), (line, index) =>
            {
                var key = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
                return new CustomsCertificateLineInput(
                    reader.ReadGuid(line, "invoice_item_id", key + "invoice_item_id").Value,
                    reader.ReadString(line, "hs_code", key + "hs_code").Value,
                    reader.ReadString(line, "origin_criterion", key + "origin_criterion").Value,
                    reader.ReadString(line, "origin_criterion_detail", key + "origin_criterion_detail").Value,
                    reader.ReadDecimal(line, "gross_weight_kg", key + "gross_weight_kg").Value);
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CancelCustomsCertificateCommand"/>.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelCustomsCertificateCommand> CancellationAsync(Guid id, JsonElement body, IValidator<CancelCustomsCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelCustomsCertificateCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ReplaceCustomsCertificateCommand"/>.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReplaceCustomsCertificateCommand> ReplacementAsync(Guid id, JsonElement body, IValidator<ReplaceCustomsCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReplaceCustomsCertificateCommand
        {
            Id = id,
            Reason = reader.ReadString(body, "reason"),
            IssuingAuthority = reader.ReadString(body, "issuing_authority"),
            IssuingPlace = reader.ReadString(body, "issuing_place"),
            IssuedOn = reader.ReadDateOnly(body, "issued_on"),
            TransportDetails = reader.ReadString(body, "transport_details"),
            Remarks = reader.ReadString(body, "remarks"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<T>?> Lines<T>(Optional<IReadOnlyList<JsonElement>?> read, Func<JsonElement, int, T> map) =>
        !read.HasValue ? default : new Optional<IReadOnlyList<T>?>(read.Value?.Select(map).ToList());
}
