<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GrantsInnovation\Models\InvoiceComplianceCheck;

/**
 * @mixin InvoiceComplianceCheck
 */
final class InvoiceCheckResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'project_id' => filled($this->project_id) ? (string) $this->project_id : null,
            'dossier_id' => filled($this->dossier_id) ? (string) $this->dossier_id : null,
            'purchase_order_id' => filled($this->purchase_order_id) ? (string) $this->purchase_order_id : null,
            'inbound_invoice_id' => filled($this->inbound_invoice_id) ? (string) $this->inbound_invoice_id : null,
            'invoice_number' => $this->invoice_number,
            'supplier_name' => $this->supplier_name,
            'expected_cup_code' => $this->expected_cup_code,
            'expected_statutory_clause' => $this->expected_statutory_clause,
            'cup_found' => $this->cup_found,
            'clause_found' => $this->clause_found,
            'xml_matched_fields' => $this->xml_matched_fields,
            'xml_snippet' => $this->xml_snippet,
            'compliance_status' => $this->compliance_status->value,
            'regularization_document_type' => $this->regularization_document_type,
            'regularization_notes' => $this->regularization_notes,
            'regularization_draft' => $this->regularization_draft,
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'resolved_by' => filled($this->resolved_by) ? (string) $this->resolved_by : null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
