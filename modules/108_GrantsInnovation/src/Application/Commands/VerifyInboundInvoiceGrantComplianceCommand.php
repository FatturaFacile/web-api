<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Commands;

use Modules\GrantsInnovation\Application\Services\ProjectService;
use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;
use Modules\GrantsInnovation\Domain\Services\FatturaPaInspector;
use Modules\GrantsInnovation\Models\InvoiceComplianceCheck;

/**
 * Verifies an inbound FatturaPA (XML of the SDI inbound flow) against the subsidised project it is booked on: the CUP in CodiceCUP and the statutory
 * clause in Causale / AltriDatiGestionali. The outcome is stored as a compliance check; a new scan of the same inbound invoice replaces the previous result
 * (and drops a regularisation that no longer applies).
 */
final class VerifyInboundInvoiceGrantComplianceCommand
{
    public function __construct(private readonly ProjectService $projects, private readonly FatturaPaInspector $inspector) {}

    public function handle(string $projectId, string $xml, ?string $dossierId = null, ?string $purchaseOrderId = null, ?string $inboundInvoiceId = null): InvoiceComplianceCheck
    {
        $project = $this->projects->find($projectId);
        $findings = $this->inspector->inspect($xml, $project->cup_code, $project->statutory_clause_template);
        $status = ComplianceStatus::fromFindings($findings['cup_found'], $findings['clause_found']);

        $check = $inboundInvoiceId === null
            ? new InvoiceComplianceCheck
            : (InvoiceComplianceCheck::query()->where('project_id', $project->id)->where('inbound_invoice_id', $inboundInvoiceId)->first() ?? new InvoiceComplianceCheck);

        $regularized = $check->exists && $check->compliance_status === ComplianceStatus::Regularized;

        $check->forceFill([
            'project_id' => $project->id,
            'dossier_id' => $dossierId ?? $check->dossier_id,
            'purchase_order_id' => $purchaseOrderId ?? $check->purchase_order_id,
            'inbound_invoice_id' => $inboundInvoiceId ?? $check->inbound_invoice_id,
            'invoice_number' => $findings['invoice_number'],
            'supplier_name' => $findings['supplier_name'],
            'expected_cup_code' => $project->cup_code,
            'expected_statutory_clause' => $project->statutory_clause_template,
            'cup_found' => $findings['cup_found'],
            'clause_found' => $findings['clause_found'],
            'xml_matched_fields' => $findings['matched_fields'],
            'xml_snippet' => $findings['snippet'],
            // A regularised invoice whose original XML is scanned again keeps the regularised state: the integration lives on another document.
            'compliance_status' => ($regularized && $status->isOpen() ? ComplianceStatus::Regularized : $status)->value,
        ]);

        if ($status === ComplianceStatus::Compliant) {
            $check->forceFill(['regularization_draft' => null, 'resolved_at' => $check->resolved_at ?? now()]);
        }

        $check->save();

        return $check->refresh();
    }
}
