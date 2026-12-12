// <copyright file="LotCoaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.SafetySheets;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the command of the certificate of analysis upload.
/// </summary>
public static class LotCoaPayload
{
    /// <summary>
    /// Reads the command that stores the certificate of analysis of a lot.
    /// </summary>
    /// <param name="form">The multipart fields as an object.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The lot.</param>
    /// <param name="file">The uploaded file.</param>
    /// <returns>The command.</returns>
    public static UploadLotCoaCommand Upload(JsonElement form, JsonFieldReader reader, Guid id, SafetySheetFile? file)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UploadLotCoaCommand(id, file)
        {
            CoaReference = reader.ReadString(form, "coa_reference"),
            CertificationScheme = reader.ReadString(form, "certification_scheme"),
            CertificationDate = reader.ReadDateOnly(form, "certification_date"),
        };
    }
}
