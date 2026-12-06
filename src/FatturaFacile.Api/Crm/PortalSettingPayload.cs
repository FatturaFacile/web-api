// <copyright file="PortalSettingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Crm.Portal;
using FluentValidation;

namespace FatturaFacile.Api.Crm;

/// <summary>
/// The fields of a portal settings request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class PortalSettingPayload
{
    private readonly JsonFieldReader _reader;

    private PortalSettingPayload(JsonFieldReader reader, SavePortalSettingCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the save command built from the body.
    /// </summary>
    public SavePortalSettingCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PortalSettingPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SavePortalSettingCommand
        {
            PortalSlug = reader.ReadString(body, "portal_slug"),
            CustomDomain = reader.ReadString(body, "custom_domain"),
            LogoUrl = reader.ReadString(body, "logo_url"),
            FaviconUrl = reader.ReadString(body, "favicon_url"),
            PrimaryColor = reader.ReadString(body, "primary_color"),
            SecondaryColor = reader.ReadString(body, "secondary_color"),
            SupportEmail = reader.ReadString(body, "support_email"),
            PrivacyPolicyUrl = reader.ReadString(body, "privacy_policy_url"),
            RequireOtp = reader.ReadBoolean(body, "require_otp"),
            AllowPartialPayments = reader.ReadBoolean(body, "allow_partial_payments"),
        };
        return new PortalSettingPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SavePortalSettingCommand> EnsureTypesAsync(IValidator<SavePortalSettingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}
