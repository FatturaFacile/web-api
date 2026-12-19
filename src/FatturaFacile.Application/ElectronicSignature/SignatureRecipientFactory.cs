// <copyright file="SignatureRecipientFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Applies the rules of the recipients of a new envelope: at least one who acts, no duplicate address, a phone number for the SMS
/// code, a second factor for the advanced and qualified tiers, and only the identity checks the built-in engine can run.
/// </summary>
/// <param name="secrets">The protector of secrets.</param>
public sealed class SignatureRecipientFactory(ISecretProtector secrets)
{
    /// <summary>Builds the recipients of an envelope.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="inputs">The recipients as asked.</param>
    /// <param name="level">The tier required.</param>
    /// <param name="routingMode">The routing.</param>
    /// <param name="format">The format of the document, which decides whether the signature boxes apply.</param>
    /// <returns>The recipients, waiting for their turn.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A rule of the recipients is broken.</exception>
    public IReadOnlyList<SignatureRecipient> Build(Guid envelopeId, IReadOnlyList<SignatureRecipientInput> inputs, string level, string routingMode, string format)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (inputs.Count > SignatureDefaults.MaxRecipients)
        {
            throw SignatureErrors.TooManyRecipients();
        }

        var result = new List<SignatureRecipient>(inputs.Count);
        var emails = new HashSet<string>(StringComparer.Ordinal);
        var acting = 0;
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var role = string.IsNullOrEmpty(input.Role) ? SignatureRecipientRoles.Signer : input.Role;
            var method = string.IsNullOrEmpty(input.AuthMethod) ? SignatureAuthMethods.EmailLink : input.AuthMethod;
            var email = input.Email!.Trim().ToLowerInvariant();
            if (!emails.Add(email))
            {
                throw SignatureErrors.DuplicateRecipient();
            }

            var acts = SignatureRecipientRoles.Acts(role);
            if (acts)
            {
                acting++;
                Check(level, method, input.Phone);
            }

            result.Add(new SignatureRecipient
            {
                EnvelopeId = envelopeId,
                SigningOrder = string.Equals(routingMode, SignatureRoutingModes.Parallel, StringComparison.Ordinal) ? 1 : Math.Max(1, input.SigningOrder ?? (index + 1)),
                Role = role,
                FullName = input.FullName!.Trim(),
                Email = email,
                Phone = string.IsNullOrEmpty(input.Phone) ? null : input.Phone,
                IdentityMetadataProtected = Identity(input.Identity),
                AuthMethod = method,
                SignatureBoxJson = acts && string.Equals(format, SignatureDocuments.Pades, StringComparison.Ordinal) && input.SignatureBox is { } box ? SignatureJson.Write(box) : null,
                Status = SignatureRecipientStatuses.Waiting,
            });
        }

        return acting == 0 ? throw SignatureErrors.NoSigner() : result;
    }

    private static void Check(string level, string method, string? phone)
    {
        if (!string.Equals(level, SignatureLevels.Fes, StringComparison.Ordinal) && string.Equals(method, SignatureAuthMethods.EmailLink, StringComparison.Ordinal))
        {
            throw SignatureErrors.StrongAuthenticationRequired();
        }

        if (!string.Equals(method, SignatureAuthMethods.EmailLink, StringComparison.Ordinal)
            && !string.Equals(method, SignatureAuthMethods.SmsOtp, StringComparison.Ordinal)
            && !string.Equals(method, SignatureAuthMethods.GraphometricTablet, StringComparison.Ordinal))
        {
            throw SignatureErrors.AuthMethodNotSupported();
        }

        if (string.Equals(method, SignatureAuthMethods.SmsOtp, StringComparison.Ordinal) && string.IsNullOrEmpty(phone))
        {
            throw SignatureErrors.PhoneRequired();
        }
    }

    private static void Add(Dictionary<string, string> values, string key, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            values[key] = value;
        }
    }

    private string? Identity(SignatureIdentityInput? input)
    {
        if (input is null)
        {
            return null;
        }

        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        Add(values, "fiscal_code", input.FiscalCode);
        Add(values, "ahv_number", input.AhvNumber);
        Add(values, "country", input.Country);
        return values.Count == 0 ? null : secrets.Protect(SignatureJson.Write(values));
    }
}
