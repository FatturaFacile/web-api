// <copyright file="ValidateIdentifierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Validation;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Validates and normalises an identifier.</summary>
public sealed class ValidateIdentifierQueryHandler : IRequestHandler<ValidateIdentifierQuery, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(ValidateIdentifierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var value = request.Value!;
        var result = new Dictionary<string, object?>(StringComparer.Ordinal);
        bool valid;
        switch (request.Type)
        {
            case "uid":
                var uid = SupplierIdentifiers.SwissUid(value);
                valid = uid is not null;
                result["normalized"] = uid?.Number;
                result["vat_suffix"] = uid?.VatSuffix;
                break;
            case "iban":
                var iban = SupplierIdentifiers.Iban(value);
                valid = iban is not null;
                result["normalized"] = iban is null ? null : string.Join(' ', iban.Chunk(4).Select(c => new string(c)));
                result["country_code"] = iban?[..2];
                result["is_qr_iban"] = IbanValidator.IsSwissQrIban(iban);
                result["clearing_number"] = iban is null ? null : SupplierIdentifiers.ClearingNumber(iban);
                break;
            case "partita_iva":
                var partita = SupplierIdentifiers.PartitaIva(value);
                valid = partita is not null;
                result["normalized"] = partita;
                break;
            case "codice_fiscale":
                var codice = SupplierIdentifiers.CodiceFiscale(value);
                valid = codice is not null;
                result["normalized"] = codice;
                result["is_company"] = codice is { Length: 11 };
                break;
            default:
                valid = SupplierIdentifiers.IsSdiCode(value);
                result["normalized"] = valid ? value.ToUpperInvariant() : null;
                break;
        }

        result["valid"] = valid;
        result["type"] = request.Type;
        result["message_key"] = valid ? null : $"supplier_master.validation.{request.Type}_invalid";
        return Task.FromResult<IReadOnlyDictionary<string, object?>>(result);
    }
}
