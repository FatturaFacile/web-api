<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\TransferPricing\Domain\Enums\RunStatus;
use Modules\TransferPricing\Domain\Enums\RunType;

/**
 * Periodic execution of the cost plus engine (regular recharge or year-end transfer pricing adjustment).
 *
 * @property string|null $group_id
 * @property string|null $provider_company_id
 * @property string $provider_tenant_id
 * @property string $run_code
 * @property CarbonInterface $period_start
 * @property CarbonInterface $period_end
 * @property int $fiscal_year
 * @property string $period_kind
 * @property RunType $run_type
 * @property RunStatus $status
 * @property list<string> $agreement_ids
 * @property string $total_raw_costs
 * @property string $excluded_shareholder_costs
 * @property string $passthrough_costs
 * @property string $eligible_cost_base
 * @property string $applied_markup_amount
 * @property string $total_recharge_amount
 * @property string $currency
 * @property string $exchange_rate
 * @property string|null $notes
 * @property string|null $reversal_reason
 * @property string|null $approved_by
 * @property CarbonInterface|null $approved_at
 */
final class AllocationRun extends BaseEnterpriseModel
{
    protected $table = 'tp_allocation_runs';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'fiscal_year' => 'integer',
            'run_type' => RunType::class,
            'status' => RunStatus::class,
            'agreement_ids' => 'array',
            'total_raw_costs' => 'decimal:2',
            'excluded_shareholder_costs' => 'decimal:2',
            'passthrough_costs' => 'decimal:2',
            'eligible_cost_base' => 'decimal:2',
            'applied_markup_amount' => 'decimal:2',
            'total_recharge_amount' => 'decimal:2',
            'exchange_rate' => 'decimal:6',
            'approved_at' => 'datetime',
        ];
    }

    /** @return HasMany<AllocationRunLine, $this> */
    public function lines(): HasMany
    {
        return $this->hasMany(AllocationRunLine::class, 'run_id');
    }

    /** @return HasMany<RunInvoice, $this> */
    public function invoices(): HasMany
    {
        return $this->hasMany(RunInvoice::class, 'run_id');
    }

    /** @return HasOne<CountryFileDossier, $this> */
    public function dossier(): HasOne
    {
        return $this->hasOne(CountryFileDossier::class, 'run_id');
    }
}
