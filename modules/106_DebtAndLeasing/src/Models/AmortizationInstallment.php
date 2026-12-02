<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;

/**
 * One row of the unified amortization schedule of a loan or of a lease.
 *
 * @property ScheduleOwnerType $owner_type
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string $owner_id
 * @property int $installment_number
 * @property CarbonInterface $due_date
 * @property CarbonInterface $period_start_date
 * @property CarbonInterface $period_end_date
 * @property int $day_count_days
 * @property string $applied_annual_rate_percent
 * @property string $opening_principal
 * @property string $principal_share
 * @property string $interest_share
 * @property string $ancillary_fees
 * @property string $total_installment_amount
 * @property string $closing_principal
 * @property string $indirect_amortization_contribution
 * @property string $maxicanone_deferral_quota
 * @property bool $is_recalculated
 * @property InstallmentPaymentStatus $payment_status
 * @property string|null $journal_entry_id
 * @property CarbonInterface|null $posted_at
 * @property CarbonInterface|null $paid_at
 * @property CarbonInterface|null $cashflow_synced_at
 */
final class AmortizationInstallment extends BaseEnterpriseModel
{
    protected $table = 'loan_leasing_amortization_installments';

    protected function casts(): array
    {
        return [
            'owner_type' => ScheduleOwnerType::class,
            'payment_status' => InstallmentPaymentStatus::class,
            'due_date' => 'date',
            'period_start_date' => 'date',
            'period_end_date' => 'date',
            'applied_annual_rate_percent' => 'decimal:6',
            'opening_principal' => 'decimal:4',
            'principal_share' => 'decimal:4',
            'interest_share' => 'decimal:4',
            'ancillary_fees' => 'decimal:4',
            'total_installment_amount' => 'decimal:4',
            'closing_principal' => 'decimal:4',
            'indirect_amortization_contribution' => 'decimal:4',
            'maxicanone_deferral_quota' => 'decimal:4',
            'is_recalculated' => 'boolean',
            'posted_at' => 'datetime',
            'paid_at' => 'date',
            'cashflow_synced_at' => 'datetime',
        ];
    }

    public function isLocked(): bool
    {
        return $this->payment_status === InstallmentPaymentStatus::POSTED_TO_LEDGER
            || $this->payment_status === InstallmentPaymentStatus::PAID;
    }
}
