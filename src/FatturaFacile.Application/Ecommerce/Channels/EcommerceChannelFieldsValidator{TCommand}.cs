// <copyright file="EcommerceChannelFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Sales;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// The rules shared by the commands that write channels.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class EcommerceChannelFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : EcommerceChannelFields
{
    private const int CredentialMaxLength = 500;
    private const int WebhookSecretMinLength = 16;
    private const int WebhookSecretMaxLength = 128;
    private const int LocationIdMaxLength = 30;
    private const int CurrencyLength = 3;
    private const int UrlMaxLength = 2048;

    private static readonly string[] ManualOrderStatuses =
    [
        SalesOrderStatus.Draft,
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.Shipped,
        SalesOrderStatus.Completed,
        SalesOrderStatus.Cancelled,
    ];

    /// <summary>
    /// Initializes a new instance of the <see cref="EcommerceChannelFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the name, the driver and the credentials must be present.</param>
    /// <param name="hosts">The check of the hosts the server may call.</param>
    protected EcommerceChannelFieldsValidator(bool isCreate, IOutboundHostChecker hosts)
    {
        ArgumentNullException.ThrowIfNull(hosts);
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            CheckName(command, isCreate, failures);
            CheckDriver(command, isCreate, failures);
            CheckSwitches(command, failures);
            CheckWebhookSecret(command, failures);
            CheckSettings(command, failures);
            await CheckApiUrlAsync(command, hosts, failures, cancellationToken).ConfigureAwait(false);
            await CheckCredentialsAsync(command, isCreate, hosts, failures, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static bool IsApiVersion(string value) =>
        value.Length == 7 && value[4] == '-' && value.Where((_, index) => index != 4).All(char.IsAsciiDigit);

    private static string Label(string field) => field.Replace('_', ' ');

    private static void Add(List<ValidationFailure> failures, string field, string message) =>
        failures.Add(new ValidationFailure(field, message));

    private static void CheckName(TCommand command, bool isCreate, List<ValidationFailure> failures)
    {
        if (!command.Name.HasValue)
        {
            if (isCreate)
            {
                Add(failures, "name", "The name field is required.");
            }

            return;
        }

        if (string.IsNullOrWhiteSpace(command.Name.Value))
        {
            Add(failures, "name", "The name field is required.");
        }
        else if (command.Name.Value.Length > EcommerceChannel.NameMaxLength)
        {
            Add(failures, "name", $"The name field must not be greater than {EcommerceChannel.NameMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckDriver(TCommand command, bool isCreate, List<ValidationFailure> failures)
    {
        if (!command.Driver.HasValue)
        {
            if (isCreate)
            {
                Add(failures, "driver", "The driver field is required.");
            }

            return;
        }

        if (command.Driver.Value is null)
        {
            Add(failures, "driver", "The driver field is required.");
        }
        else if (!EcommerceDrivers.All.Contains(command.Driver.Value, StringComparer.Ordinal))
        {
            Add(failures, "driver", "The selected driver is invalid.");
        }
    }

    private static void CheckSwitches(TCommand command, List<ValidationFailure> failures)
    {
        foreach (var (field, value) in new[]
        {
            ("is_active", command.IsActive),
            ("sync_stock_enabled", command.SyncStockEnabled),
            ("sync_orders_enabled", command.SyncOrdersEnabled),
        })
        {
            if (value.HasValue && value.Value is null)
            {
                Add(failures, field, $"The {Label(field)} field must be true or false.");
            }
        }
    }

    private static void CheckWebhookSecret(TCommand command, List<ValidationFailure> failures)
    {
        if (command.WebhookSecret.Value is not { } secret)
        {
            return;
        }

        if (secret.Length < WebhookSecretMinLength)
        {
            Add(failures, "webhook_secret", $"The webhook secret field must be at least {WebhookSecretMinLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
        else if (secret.Length > WebhookSecretMaxLength)
        {
            Add(failures, "webhook_secret", $"The webhook secret field must not be greater than {WebhookSecretMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckSettings(TCommand command, List<ValidationFailure> failures)
    {
        if (command.Settings.Value is not { } settings)
        {
            return;
        }

        if (settings.TryGetValue("order_status_map", out var map) && map.ValueKind != JsonValueKind.Null)
        {
            CheckStatusMap(map, failures);
        }

        CheckText(settings, "location_id", LocationIdMaxLength, failures);
        if (settings.TryGetValue("api_version", out var version) && version.ValueKind != JsonValueKind.Null
            && (version.ValueKind != JsonValueKind.String || !IsApiVersion(version.GetString()!)))
        {
            Add(failures, "settings.api_version", "The settings.api version field format is invalid.");
        }

        if (settings.TryGetValue("currency", out var currency) && currency.ValueKind != JsonValueKind.Null
            && (currency.ValueKind != JsonValueKind.String || currency.GetString()!.Length != CurrencyLength))
        {
            Add(failures, "settings.currency", $"The settings.currency field must be {CurrencyLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }

        CheckPositiveInteger(settings, "language_id", failures);
        CheckPositiveInteger(settings, "category_id", failures);
    }

    private static void CheckStatusMap(JsonElement map, List<ValidationFailure> failures)
    {
        if (map.ValueKind != JsonValueKind.Object)
        {
            Add(failures, "settings.order_status_map", "The settings.order status map field must be an array.");
            return;
        }

        foreach (var (name, status) in map.Deserialize<Dictionary<string, JsonElement>>() ?? [with(StringComparer.Ordinal)])
        {
            var field = $"settings.order_status_map.{name}";
            if (status.ValueKind != JsonValueKind.String)
            {
                Add(failures, field, $"The {Label(field)} field must be a string.");
            }
            else if (!ManualOrderStatuses.Contains(status.GetString(), StringComparer.Ordinal))
            {
                Add(failures, field, $"The selected {Label(field)} is invalid.");
            }
        }
    }

    private static void CheckText(IReadOnlyDictionary<string, JsonElement> settings, string key, int max, List<ValidationFailure> failures)
    {
        if (!settings.TryGetValue(key, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        var field = "settings." + key;
        if (value.ValueKind != JsonValueKind.String)
        {
            Add(failures, field, $"The {Label(field)} field must be a string.");
        }
        else if (value.GetString()!.Length > max)
        {
            Add(failures, field, $"The {Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckPositiveInteger(IReadOnlyDictionary<string, JsonElement> settings, string key, List<ValidationFailure> failures)
    {
        if (!settings.TryGetValue(key, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        var field = "settings." + key;
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var number))
        {
            Add(failures, field, $"The {Label(field)} field must be an integer.");
        }
        else if (number < 1)
        {
            Add(failures, field, $"The {Label(field)} field must be at least 1.");
        }
    }

    private static bool LooksLikePublicUrl(string url, out string host)
    {
        host = string.Empty;
        if (url.Length > UrlMaxLength || url.Any(ch => char.IsControl(ch) || char.IsWhiteSpace(ch) || ch == '\\'))
        {
            return false;
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) || uri.Host.Length == 0 || uri.UserInfo.Length > 0)
        {
            return false;
        }

        host = uri.IdnHost;
        return true;
    }

    private static async Task CheckApiUrlAsync(TCommand command, IOutboundHostChecker hosts, List<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        if (command.ApiUrl.Value is not { } url)
        {
            return;
        }

        if (url.Length > EcommerceChannel.ApiUrlMaxLength)
        {
            Add(failures, "api_url", $"The api url field must not be greater than {EcommerceChannel.ApiUrlMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
        else if (!LooksLikePublicUrl(url, out var host) || !await hosts.IsPublicHostAsync(host, cancellationToken).ConfigureAwait(false))
        {
            Add(failures, "api_url", "The URL must be a public http or https address.");
        }
    }

    private static async Task CheckCredentialsAsync(TCommand command, bool isCreate, IOutboundHostChecker hosts, List<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        if (!command.Credentials.HasValue)
        {
            if (isCreate)
            {
                Add(failures, "credentials", "The credentials field is required.");
            }

            return;
        }

        if (command.Credentials.Value is not { } credentials)
        {
            Add(failures, "credentials", isCreate ? "The credentials field is required." : "The credentials field must be an array.");
            return;
        }

        foreach (var (key, _) in credentials.Where(c => c.Value?.Length > CredentialMaxLength))
        {
            Add(failures, $"credentials.{key}", $"The credentials.{key} field must not be greater than {CredentialMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }

        if (credentials.TryGetValue("shop_domain", out var shop) && shop?.Length <= CredentialMaxLength)
        {
            var domain = shop.ToLowerInvariant();
            if (!ShopDomain.IsBareHost(domain) || (!ShopDomain.IsMyShopifyDomain(domain) && !await hosts.IsPublicHostAsync(domain, cancellationToken).ConfigureAwait(false)))
            {
                Add(failures, "credentials.shop_domain", "The URL must be a public http or https address.");
            }
        }
    }
}
