// <copyright file="PaymentTermPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Catalog;

/// <summary>
/// The fields of a payment term request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class PaymentTermPayload
{
    private readonly JsonFieldReader _reader;

    private PaymentTermPayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public Optional<string?> Code { get; private init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public Optional<string?> Name { get; private init; }

    /// <summary>
    /// Gets the net days.
    /// </summary>
    public Optional<int?> Days { get; private init; }

    /// <summary>
    /// Gets the end-of-month flag.
    /// </summary>
    public Optional<bool?> EndOfMonth { get; private init; }

    /// <summary>
    /// Gets the early-payment discount percentage.
    /// </summary>
    public Optional<decimal?> DiscountPercent { get; private init; }

    /// <summary>
    /// Gets the early-payment discount days.
    /// </summary>
    public Optional<int?> DiscountDays { get; private init; }

    /// <summary>
    /// Gets the SDI payment-terms code.
    /// </summary>
    public Optional<string?> SdiTermsCode { get; private init; }

    /// <summary>
    /// Gets the installments.
    /// </summary>
    public Optional<IReadOnlyList<PaymentTermInstallmentInput>?> Installments { get; private init; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PaymentTermPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new PaymentTermPayload(reader)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Days = reader.ReadInt(body, "days"),
            EndOfMonth = reader.ReadBoolean(body, "end_of_month"),
            DiscountPercent = reader.ReadDecimal(body, "discount_percent"),
            DiscountDays = reader.ReadInt(body, "discount_days"),
            SdiTermsCode = reader.ReadString(body, "sdi_terms_code"),
            Installments = reader.ReadArray(body, "installments").Select((item, index) =>
            {
                var key = "installments." + index.ToString(CultureInfo.InvariantCulture);
                return new PaymentTermInstallmentInput(
                    reader.ReadDecimal(item, "percent", key + ".percent").Value,
                    reader.ReadInt(item, "days", key + ".days").Value);
            }),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SavePaymentTermCommand> EnsureTypesAsync(SavePaymentTermCommand command, IValidator<SavePaymentTermCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The term to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SavePaymentTermCommand ToCommand(Guid? id) => new(id)
    {
        Code = Code,
        Name = Name,
        Days = Days,
        EndOfMonth = EndOfMonth,
        DiscountPercent = DiscountPercent,
        DiscountDays = DiscountDays,
        SdiTermsCode = SdiTermsCode,
        Installments = Installments,
    };
}
