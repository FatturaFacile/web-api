// <copyright file="SelfBillingAcceptanceForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Application.SupplierPortals.SelfBilling;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>The signed acceptance of a self-billing agreement, with the scanned document when there is one.</summary>
public sealed class SelfBillingAcceptanceForm
{
    /// <summary>Gets or sets the day the supplier signed.</summary>
    [FromForm(Name = "signed_on")]
    public DateOnly? SignedOn { get; set; }

    /// <summary>Gets or sets the reference of the signature.</summary>
    [FromForm(Name = "reference")]
    public string? Reference { get; set; }

    /// <summary>Gets or sets the signed document.</summary>
    [FromForm(Name = "document")]
    public IFormFile? Document { get; set; }

    /// <summary>Reads the form.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordSelfBillingAcceptanceCommand> ReadAsync(Guid id, SelfBillingAcceptanceForm? form, CancellationToken cancellationToken) =>
        (form ?? new SelfBillingAcceptanceForm()).ReadCoreAsync(id, cancellationToken);

    private async Task<RecordSelfBillingAcceptanceCommand> ReadCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        byte[] bytes = [];
        if (Document is { Length: > SupplierDocumentIntake.MaxBytes })
        {
            throw SupplierPortalErrors.Invalid("file_too_large", "document", "The file is too large.");
        }

        if (Document is { Length: > 0 })
        {
            var stream = new MemoryStream();
            await using (stream.ConfigureAwait(false))
            {
                await Document.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
                bytes = stream.ToArray();
            }
        }

        return new RecordSelfBillingAcceptanceCommand(id, SignedOn, Reference, bytes);
    }
}
