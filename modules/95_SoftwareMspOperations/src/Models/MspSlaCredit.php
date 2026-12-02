<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\CreditStatus;

/**
 * Service credit computed for the breached SLA targets of a contract in a period.
 *
 * @property Carbon|null $period_start
 * @property Carbon|null $period_end
 * @property int $breach_count
 * @property string $gross_amount
 * @property string|null $cap_amount
 * @property string $credit_amount
 * @property CreditStatus $status
 * @property array<string, mixed>|null $detail
 */
final class MspSlaCredit extends BaseEnterpriseModel
{
    protected $table = 'msp_sla_credits';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'breach_count' => 'integer',
            'gross_amount' => 'decimal:2',
            'cap_amount' => 'decimal:2',
            'credit_amount' => 'decimal:2',
            'status' => CreditStatus::class,
            'detail' => 'array',
        ];
    }

    /**
     * @return BelongsTo<MspContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(MspContract::class, 'msp_contract_id');
    }
}
