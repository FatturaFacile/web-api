<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissAuthorityLevel;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissVatMethod;

/**
 * Schedule of the provisional installments and final settlement of one Swiss tax authority level for a tax year.

 *
 * @property SwissAuthorityLevel $authority_level
 * @property SwissVatMethod $vat_method
 * @property CarbonInterface|null $synced_on
 */
final class SwissTaxInstallmentSchedule extends BaseEnterpriseModel
{
    protected $table = 'tpc_swiss_schedules';

    protected function casts(): array
    {
        return [
            'tax_year' => 'integer',
            'authority_level' => SwissAuthorityLevel::class,
            'vat_method' => SwissVatMethod::class,
            'ytd_profit' => 'decimal:2',
            'ytd_capital' => 'decimal:2',
            'paid_advances_total' => 'decimal:2',
            'estimated_final_tax_liability' => 'decimal:2',
            'estimated_balance_delta' => 'decimal:2',
            'compensatory_interest_rate' => 'float',
            'default_interest_rate' => 'float',
            'calculated_interest_delta' => 'decimal:2',
            'remunerative_interest' => 'decimal:2',
            'default_interest' => 'decimal:2',
            'synced_on' => 'date',
        ];
    }

    /**
     * @return HasMany<SwissTaxInstallment, $this>
     */
    public function installments(): HasMany
    {
        return $this->hasMany(SwissTaxInstallment::class, 'schedule_id')->orderBy('installment_number');
    }
}
