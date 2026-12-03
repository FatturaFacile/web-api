<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;

/**
 * Result of the CUP and statutory clause check of one inbound supplier invoice.
 *
 * @property string $project_id
 * @property string|null $dossier_id
 * @property string|null $purchase_order_id
 * @property string|null $inbound_invoice_id
 * @property string|null $invoice_number
 * @property string|null $supplier_name
 * @property string|null $expected_cup_code
 * @property string|null $expected_statutory_clause
 * @property bool $cup_found
 * @property bool $clause_found
 * @property array<int, array<string, mixed>>|null $xml_matched_fields
 * @property string|null $xml_snippet
 * @property ComplianceStatus $compliance_status
 * @property string|null $regularization_document_type
 * @property string|null $regularization_notes
 * @property array<string, mixed>|null $regularization_draft
 * @property CarbonInterface|null $resolved_at
 * @property string|null $resolved_by
 */
final class InvoiceComplianceCheck extends BaseEnterpriseModel
{
    protected $table = 'grants_invoice_compliance_checks';

    protected function casts(): array
    {
        return [
            'compliance_status' => ComplianceStatus::class,
            'cup_found' => 'boolean',
            'clause_found' => 'boolean',
            'xml_matched_fields' => 'array',
            'regularization_draft' => 'array',
            'resolved_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<InnovationProject, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(InnovationProject::class, 'project_id');
    }
}
