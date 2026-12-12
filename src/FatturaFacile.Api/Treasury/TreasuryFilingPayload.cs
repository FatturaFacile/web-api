// <copyright file="TreasuryFilingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.F24;
using FatturaFacile.Application.Treasury.SddMandates;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>Reads the bodies of the F24 filing and SDD mandate forms.</summary>
public static class TreasuryFilingPayload
{
    /// <summary>Reads a submission.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SubmitF24Command> SubmitAsync(Guid id, JsonElement body, IValidator<SubmitF24Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new SubmitF24Command(id, reader.ReadString(body, "reference")), validator, cancellationToken);
    }

    /// <summary>Reads a rejection.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RejectF24Command> RejectAsync(Guid id, JsonElement body, IValidator<RejectF24Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new RejectF24Command(id, reader.ReadString(body, "reason")), validator, cancellationToken);
    }

    /// <summary>Reads a tax credit.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SaveF24TaxCreditCommand> TaxCreditAsync(JsonElement body, IValidator<SaveF24TaxCreditCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveF24TaxCreditCommand
        {
            TaxCode = reader.ReadString(body, "tax_code"),
            ReferenceYear = reader.ReadString(body, "reference_year"),
            AvailableAmount = reader.ReadDecimal(body, "available_amount"),
            Origin = reader.ReadString(body, "origin"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a quietanza form.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="form">The form fields as JSON.</param>
    /// <param name="receipt">The receipt file.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RegisterF24QuietanzaCommand> QuietanzaAsync(Guid id, JsonElement form, TreasuryUpload? receipt, IValidator<RegisterF24QuietanzaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterF24QuietanzaCommand
        {
            Id = id,
            QuietanzaDate = reader.ReadDateOnly(form, "quietanza_date"),
            QuietanzaProtocol = reader.ReadString(form, "quietanza_protocol"),
            QuietanzaBankReference = reader.ReadString(form, "quietanza_bank_reference"),
            Receipt = receipt,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new mandate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateSddMandateCommand> MandateAsync(JsonElement body, IValidator<CreateSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSddMandateCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            MandateReference = reader.ReadString(body, "mandate_reference"),
            Scheme = reader.ReadString(body, "scheme"),
            SequenceMode = reader.ReadString(body, "sequence_mode"),
            SignatureDate = reader.ReadDateOnly(body, "signature_date"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            DebtorName = reader.ReadString(body, "debtor_name"),
            DebtorIban = reader.ReadString(body, "debtor_iban"),
            DebtorBic = reader.ReadString(body, "debtor_bic"),
            CreditorIdentifier = reader.ReadString(body, "creditor_identifier"),
            NoticeDays = reader.ReadInt(body, "notice_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an amendment.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AmendSddMandateCommand> AmendmentAsync(Guid id, JsonElement body, IValidator<AmendSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AmendSddMandateCommand
        {
            Id = id,
            MandateReference = reader.ReadString(body, "mandate_reference"),
            DebtorName = reader.ReadString(body, "debtor_name"),
            DebtorIban = reader.ReadString(body, "debtor_iban"),
            DebtorBic = reader.ReadString(body, "debtor_bic"),
            NoticeDays = reader.ReadInt(body, "notice_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a suspension.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SuspendSddMandateCommand> SuspensionAsync(Guid id, JsonElement body, IValidator<SuspendSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new SuspendSddMandateCommand(id, reader.ReadString(body, "reason")), validator, cancellationToken);
    }

    /// <summary>Reads a revocation.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RevokeSddMandateCommand> RevocationAsync(Guid id, JsonElement body, IValidator<RevokeSddMandateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new RevokeSddMandateCommand(id, reader.ReadString(body, "reason")), validator, cancellationToken);
    }

    /// <summary>Reads an uploaded file, at most one byte over the size limit.</summary>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The upload, or <see langword="null"/> when no file was sent.</returns>
    public static async Task<TreasuryUpload?> UploadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var buffer = new byte[(int)Math.Min(file.Length, (TreasuryUploadRules.MaxKilobytes * 1024L) + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new TreasuryUpload(file.FileName, buffer);
    }

    /// <summary>Turns the text fields of a multipart form into a JSON object.</summary>
    /// <param name="form">The form.</param>
    /// <returns>The object.</returns>
    public static JsonElement ToJson(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return JsonSerializer.SerializeToElement(form.ToDictionary(f => f.Key, f => f.Value.ToString(), StringComparer.Ordinal));
    }
}
