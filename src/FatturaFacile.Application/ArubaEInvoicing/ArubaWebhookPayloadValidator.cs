// <copyright file="ArubaWebhookPayloadValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates the fields of a call of the webhook; the rules depend on the endpoint.</summary>
public sealed class ArubaWebhookPayloadValidator : AbstractValidator<ArubaWebhookPayload>
{
    /// <summary>The status Aruba sends when it sent an invoice to the SDI.</summary>
    public const string StatusSent = "Inviata";

    /// <summary>The status Aruba sends when it could not process an invoice.</summary>
    public const string StatusError = "Errore Elaborazione";

    private const int MaxCountry = 2;
    private const int MaxCode = 30;
    private const int MaxNotifyType = 20;

    private static readonly string[] Directions = ["IN", "OUT"];

    /// <summary>Initializes a new instance of the <see cref="ArubaWebhookPayloadValidator"/> class.</summary>
    public ArubaWebhookPayloadValidator()
    {
        _ = RuleFor(p => p).Custom((payload, context) =>
        {
            var fields = payload.Fields;
            Required(context, fields, "username");
            Endpoint(context, payload.Endpoint, fields);
        });
    }

    private static void Endpoint(ValidationContext<ArubaWebhookPayload> context, string name, IReadOnlyDictionary<string, string?> fields)
    {
        if (string.Equals(name, ArubaWebhookEndpoints.UpdateUsage, StringComparison.Ordinal))
        {
            Space(context, fields, "maxSpaceKB");
            Space(context, fields, "usedSpaceKB");
            return;
        }

        Account(context, fields);
        if (string.Equals(name, ArubaWebhookEndpoints.CreateInvoice, StringComparison.Ordinal))
        {
            Required(context, fields, "sdiIdentification");
            Required(context, fields, "sdiInvoiceFileName");
            Base64(context, fields, "invoiceXmlBase64");
            Required(context, fields, "sdiMetadataFileName");
            Base64(context, fields, "metadataXmlBase64");
        }
        else if (string.Equals(name, ArubaWebhookEndpoints.CreateNotification, StringComparison.Ordinal))
        {
            Notification(context, fields);
        }
        else
        {
            InvoiceStatus(context, fields);
        }
    }

    private static bool Has(IReadOnlyDictionary<string, string?> fields, string key) => fields.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value);

    private static void Required(ValidationContext<ArubaWebhookPayload> context, IReadOnlyDictionary<string, string?> fields, string key, int? max = null)
    {
        if (!Has(fields, key))
        {
            context.AddFailure(key, $"The {key} field is required.");
        }
        else if (max is { } limit && fields[key]!.Length > limit)
        {
            context.AddFailure(key, string.Create(CultureInfo.InvariantCulture, $"The {key} field must not be greater than {limit} characters."));
        }
    }

    private static void Account(ValidationContext<ArubaWebhookPayload> context, IReadOnlyDictionary<string, string?> fields)
    {
        Required(context, fields, "countryCode", MaxCountry);
        Required(context, fields, "vatCode", MaxCode);
        Required(context, fields, "fiscalCode", MaxCode);
    }

    private static void Base64(ValidationContext<ArubaWebhookPayload> context, IReadOnlyDictionary<string, string?> fields, string key)
    {
        Required(context, fields, key);
        if (Has(fields, key))
        {
            var value = fields[key]!;
            Span<byte> buffer = new byte[value.Length];
            if (!Convert.TryFromBase64String(value, buffer, out _))
            {
                context.AddFailure(key, $"The {key} field must be base64 encoded.");
            }
        }
    }

    private static void Date(ValidationContext<ArubaWebhookPayload> context, IReadOnlyDictionary<string, string?> fields, string key)
    {
        if (Has(fields, key) && !DateTimeOffset.TryParse(fields[key], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out _))
        {
            context.AddFailure(key, $"The {key} field must be a valid date.");
        }
    }

    private static void Space(ValidationContext<ArubaWebhookPayload> context, IReadOnlyDictionary<string, string?> fields, string key)
    {
        Required(context, fields, key);
        if (Has(fields, key) && !(decimal.TryParse(fields[key], NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && value is >= 0 and <= int.MaxValue))
        {
            context.AddFailure(key, $"The {key} field must be a number.");
        }
    }

    private static void Notification(ValidationContext<ArubaWebhookPayload> context, IReadOnlyDictionary<string, string?> fields)
    {
        if (!Has(fields, "inOut"))
        {
            context.AddFailure("inOut", "The inOut field is required.");
        }
        else if (!Directions.Contains(fields["inOut"], StringComparer.OrdinalIgnoreCase))
        {
            context.AddFailure("inOut", "The selected inOut is invalid.");
        }

        Required(context, fields, "notifyType", MaxNotifyType);
        Required(context, fields, "sdiIdentification");
        Required(context, fields, "notifyFileName");
        Base64(context, fields, "notifyXmlBase64");
        Date(context, fields, "notificationDate");
    }

    private static void InvoiceStatus(ValidationContext<ArubaWebhookPayload> context, IReadOnlyDictionary<string, string?> fields)
    {
        Required(context, fields, "invoiceFileName");
        if (!fields.ContainsKey("sdiIdentification"))
        {
            context.AddFailure("sdiIdentification", "The sdiIdentification field must be present.");
        }

        if (!Has(fields, "status"))
        {
            context.AddFailure("status", "The status field is required.");
        }
        else if (!string.Equals(fields["status"], StatusSent, StringComparison.Ordinal) && !string.Equals(fields["status"], StatusError, StringComparison.Ordinal))
        {
            context.AddFailure("status", "The selected status is invalid.");
        }
        else if (string.Equals(fields["status"], StatusError, StringComparison.Ordinal) && !Has(fields, "errorDescription"))
        {
            context.AddFailure("errorDescription", "The errorDescription field is required when status is Errore Elaborazione.");
        }

        Date(context, fields, "updateDate");
    }
}
