<?php

declare(strict_types=1);

namespace Modules\Quality\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A non-conformity of the quality management system: something that does not meet a requirement, from a supplier, a
 * customer complaint, an internal observation, an audit or manufacturing. It is investigated, handled with corrective
 * and preventive actions (CAPA) and closed. Related records are referenced by id only (contact, manufacturing
 * non-conformance, audit finding).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $number
 * @property string $title
 * @property string|null $description
 * @property string $source
 * @property string $severity
 * @property string $status
 * @property Carbon $detected_at
 * @property string|null $detected_by
 * @property string|null $owner_id
 * @property string|null $contact_id
 * @property string|null $mfg_non_conformance_id
 * @property string|null $audit_finding_id
 * @property string|null $containment_action
 * @property string|null $root_cause
 * @property Carbon|null $closed_at
 * @property string|null $closed_by
 * @property string|null $closure_notes
 * @property string $priority
 * @property string|null $department
 * @property Carbon|null $due_date
 * @property string|null $product_id
 * @property string|null $stock_lot_id
 * @property string|null $lot_number
 * @property string|null $purchase_order_id
 * @property string|null $sales_order_id
 * @property string|null $production_order_id
 * @property string|null $inspection_plan_id
 * @property string|null $affected_quantity
 * @property string|null $blocked_quantity
 * @property string|null $containment_type
 * @property Carbon|null $containment_completed_at
 * @property string|null $non_quality_cost
 * @property string|null $cost_currency
 */
final class QmsNonconformity extends BaseEnterpriseModel
{
    public const array Sources = ['supplier', 'customer_complaint', 'internal', 'audit', 'manufacturing'];

    public const array Severities = ['minor', 'major', 'critical'];

    public const array Priorities = ['low', 'medium', 'high', 'urgent'];

    public const array ContainmentTypes = ['quarantine', 'rework', 'scrap', 'sort', 'return_to_vendor', 'use_as_is'];

    public const array OpenStatuses = ['open', 'investigating', 'containment', 'rca_in_progress', 'capa_in_progress', 'verification'];

    protected $table = 'qms_nonconformities';

    protected function casts(): array
    {
        return [
            'detected_at' => 'date',
            'due_date' => 'date',
            'containment_completed_at' => 'datetime',
            'affected_quantity' => 'decimal:3',
            'blocked_quantity' => 'decimal:3',
            'non_quality_cost' => 'decimal:2',
            'closed_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<QmsCapaAction, $this>
     */
    public function capaActions(): HasMany
    {
        return $this->hasMany(QmsCapaAction::class, 'nonconformity_id');
    }

    /**
     * @return HasMany<QmsRcaAnalysis, $this>
     */
    public function rcaAnalyses(): HasMany
    {
        return $this->hasMany(QmsRcaAnalysis::class, 'nonconformity_id');
    }

    /**
     * @return HasMany<QmsEvidence, $this>
     */
    public function evidence(): HasMany
    {
        return $this->hasMany(QmsEvidence::class, 'nonconformity_id');
    }

    /**
     * @return HasMany<QmsNonconformityEvent, $this>
     */
    public function events(): HasMany
    {
        return $this->hasMany(QmsNonconformityEvent::class, 'nonconformity_id')->orderBy('seq');
    }

    public function isOpen(): bool
    {
        return in_array($this->status, self::OpenStatuses, true);
    }
}
