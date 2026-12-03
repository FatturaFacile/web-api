<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\TransferPricing\Domain\Enums\CostClassification;

/**
 * One source cost (analytical ledger entry) charged to one recipient: the audit trail of the recharge.
 *
 * @property string $run_id
 * @property string $agreement_id
 * @property string $recipient_tenant_id
 * @property string|null $recipient_company_id
 * @property CostClassification $cost_classification
 * @property CostClassification|null $original_classification
 * @property string|null $override_note
 * @property string $raw_amount
 * @property string $driver_share_pct
 * @property string $allocated_base_amount
 * @property string $markup_pct
 * @property string $markup_amount
 * @property string $total_line_amount
 * @property string|null $source_reference_type
 * @property string|null $source_reference_id
 * @property string|null $source_description
 * @property string|null $account_code
 * @property string|null $cost_center_id
 * @property CarbonInterface|null $posting_date
 * @property array<string, mixed>|null $benefit_test_evidence
 */
final class AllocationRunLine extends BaseEnterpriseModel
{
    protected $table = 'tp_allocation_run_lines';

    protected function casts(): array
    {
        return [
            'cost_classification' => CostClassification::class,
            'original_classification' => CostClassification::class,
            'raw_amount' => 'decimal:2',
            'driver_share_pct' => 'decimal:6',
            'allocated_base_amount' => 'decimal:2',
            'markup_pct' => 'decimal:4',
            'markup_amount' => 'decimal:2',
            'total_line_amount' => 'decimal:2',
            'posting_date' => 'date',
            'benefit_test_evidence' => 'array',
        ];
    }
}
