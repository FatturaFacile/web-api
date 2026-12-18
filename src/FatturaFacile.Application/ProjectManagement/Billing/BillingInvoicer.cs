// <copyright file="BillingInvoicer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Issues the sales invoice of a project billing through the sales invoice engine (Laravel "InvoicingServiceInterface::createInvoice"):
/// dated today on the calendar of the company, due after thirty days, linked to the project (and to the milestone it bills).
/// The invoice takes the jurisdiction of the contract. An invoice of an Italian contract that names a contract reference, a CIG or a CUP carries them in the contract block
/// (DatiContratto). The caller saves.
/// </summary>
/// <param name="issuer">The invoice engine.</param>
/// <param name="costing">The cost booking of the projects.</param>
public sealed class BillingInvoicer(InvoiceIssuer issuer, ProjectCosting costing)
{
    private const string ContractBlock = "contract";

    /// <summary>Creates and issues the invoice of a billing.</summary>
    /// <param name="project">The project.</param>
    /// <param name="currency">The currency of the invoice.</param>
    /// <param name="notes">The notes of the invoice.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="milestoneId">The milestone billed, or <see langword="null"/>.</param>
    /// <param name="contract">The contract whose references an Italian invoice carries, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice, tracked for insertion.</returns>
    public Task<Invoice> IssueAsync(
        PrjProject project,
        string currency,
        string notes,
        IReadOnlyList<InvoiceLineDraft> lines,
        Guid? milestoneId,
        PrjBillingContract? contract,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(lines);
        return IssueCoreAsync(project, currency, notes, lines, milestoneId, contract, cancellationToken);
    }

    /// <summary>Brings the invoiced revenue of the financial summary of a project up to date; the invoices must have been saved. The caller saves.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RefreshRevenueAsync(PrjProject project, CancellationToken cancellationToken) => costing.RollupAsync(project, cancellationToken);

    private static bool HasReference(PrjBillingContract contract) =>
        !string.IsNullOrEmpty(contract.ContractReference) || !string.IsNullOrEmpty(contract.Cig) || !string.IsNullOrEmpty(contract.Cup);

    private async Task<Invoice> IssueCoreAsync(
        PrjProject project,
        string currency,
        string notes,
        IReadOnlyList<InvoiceLineDraft> lines,
        Guid? milestoneId,
        PrjBillingContract? contract,
        CancellationToken cancellationToken)
    {
        var (date, due) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        await issuer.EnsureRateAsync(currency, date, cancellationToken).ConfigureAwait(false);
        return await issuer.IssueAsync(
            project.ContactId,
            InvoiceTypes.Standard,
            date,
            currency,
            invoice =>
            {
                BillingOverrides.None.Apply(invoice, due, notes);
                invoice.LinkProject(project.Id, milestoneId);
                if (contract is not null)
                {
                    invoice.SetFiscalFlags(contract.FiscalJurisdiction, splitPayment: false, reverseCharge: false);
                }

                if (contract is not null && BillingRules.IsItalian(contract) && HasReference(contract))
                {
                    invoice.SetPublicAdministrationReference(ContractBlock, contract.ContractReference ?? project.Id.ToString("N")[..20], contract.ContractDate, contract.Cup, contract.Cig);
                }
            },
            lines,
            cancellationToken).ConfigureAwait(false);
    }
}
