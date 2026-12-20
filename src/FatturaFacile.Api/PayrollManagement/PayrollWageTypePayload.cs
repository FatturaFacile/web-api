// <copyright file="PayrollWageTypePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Api.PayrollManagement;

/// <summary>Reads the body of the wage type routes.</summary>
public static class PayrollWageTypePayload
{
    /// <summary>Reads the body of <see cref="SaveWageTypeCommand"/>.</summary>
    /// <param name="id">The wage type to change (null to create one).</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<SaveWageTypeCommand> WageTypeAsync(Guid? id, JsonElement body, IValidator<SaveWageTypeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveWageTypeCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Kind = reader.ReadString(body, "kind"),
            SubjectToAhv = reader.ReadBoolean(body, "subject_to_ahv"),
            SubjectToAlv = reader.ReadBoolean(body, "subject_to_alv"),
            SubjectToUvg = reader.ReadBoolean(body, "subject_to_uvg"),
            SubjectToKtg = reader.ReadBoolean(body, "subject_to_ktg"),
            SubjectToBvg = reader.ReadBoolean(body, "subject_to_bvg"),
            SubjectToWithholdingTax = reader.ReadBoolean(body, "subject_to_withholding_tax"),
            IsIrregular = reader.ReadBoolean(body, "is_irregular"),
            CertificateBox = reader.ReadString(body, "certificate_box"),
            SortOrder = reader.ReadInt(body, "sort_order"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
