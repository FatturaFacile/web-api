// <copyright file="SelfInvoiceFinalizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Builds and validates the file of a self-invoice and posts it to the VAT registers (Laravel "validateAndBuildXml"). Call it inside
/// a transaction.
/// </summary>
/// <param name="lines">The lines.</param>
/// <param name="tenants">The company.</param>
/// <param name="settingsReader">The settings.</param>
/// <param name="reconciler">The reconciler of the VAT registers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SelfInvoiceFinalizer(
    IRepository<SelfInvoiceLine> lines,
    SelfInvoiceTenants tenants,
    SelfInvoiceSettingsReader settingsReader,
    SelfInvoiceVatReconciler reconciler,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Builds the file of a new draft. A draft may be stored with incomplete master data, so the missing data is reported only
    /// when the caller asks for the validation.
    /// </summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="failOnMissingData">Whether missing master data is an error.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task BuildDraftXmlAsync(SelfInvoice invoice, bool failOnMissingData, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return BuildDraftXmlCoreAsync(invoice, failOnMissingData, cancellationToken);
    }

    /// <summary>Builds the file, validates it against the schema and the rules of SDI, and posts the VAT registers.</summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="reconcileVat">Whether to post the VAT registers when the settings of the company say so.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="BusinessRuleViolationException">The master data is incomplete or the file is not valid.</exception>
    public Task ValidateAndBuildAsync(SelfInvoice invoice, bool reconcileVat, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return ValidateAndBuildCoreAsync(invoice, reconcileVat, cancellationToken);
    }

    private static void Attach(SelfInvoice invoice, string xml)
    {
        invoice.XmlContent = xml;
        invoice.XmlSha256 = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml)));
    }

    private async Task BuildDraftXmlCoreAsync(SelfInvoice invoice, bool failOnMissingData, CancellationToken cancellationToken)
    {
        var tenant = await tenants.RequireAsync(cancellationToken).ConfigureAwait(false);
        var rows = await LinesOfAsync(invoice, cancellationToken).ConfigureAwait(false);
        try
        {
            Attach(invoice, SelfInvoiceXmlBuilder.Build(invoice, rows, tenant));
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (BusinessRuleViolationException) when (!failOnMissingData)
        {
            // The draft keeps no file: the validation fails with the same error.
        }
    }

    private async Task ValidateAndBuildCoreAsync(SelfInvoice invoice, bool reconcileVat, CancellationToken cancellationToken)
    {
        var tenant = await tenants.RequireAsync(cancellationToken).ConfigureAwait(false);
        var rows = await LinesOfAsync(invoice, cancellationToken).ConfigureAwait(false);
        var xml = SelfInvoiceXmlBuilder.Build(invoice, rows, tenant);
        var errors = SelfInvoiceXmlValidator.Errors(xml);
        if (errors.Count > 0)
        {
            throw EsterometroErrors.XmlValidationFailed(string.Join("; ", errors));
        }

        Attach(invoice, xml);
        invoice.Status = SelfInvoiceStatuses.Validated;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (reconcileVat && !invoice.IsVatReconciled)
        {
            var settings = await settingsReader.FindAsync(cancellationToken).ConfigureAwait(false);
            if (settings?.AutoPostVatRegisters ?? true)
            {
                await reconciler.ReconcileAsync(invoice, rows, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private Task<IReadOnlyList<SelfInvoiceLine>> LinesOfAsync(SelfInvoice invoice, CancellationToken cancellationToken) =>
        lines.ListAsync(l => l.SelfInvoiceId == invoice.Id, cancellationToken);
}
