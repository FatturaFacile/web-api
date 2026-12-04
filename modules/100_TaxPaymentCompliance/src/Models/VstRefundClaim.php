<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Refund claim of the Verrechnungssteuer withheld on a benefit (ESTV form 25), with the date after which the claim expires.
 *
 * @property string|null $declaration_id
 * @property int $claim_year
 * @property CarbonInterface $due_date
 * @property string $gross_income
 * @property string $rate_percent
 * @property string $withheld_amount
 * @property string $refund_amount
 * @property CarbonInterface $claim_deadline
 * @property string $status
 * @property CarbonInterface|null $refunded_on
 * @property string|null $refunded_amount
 */
final class VstRefundClaim extends BaseEnterpriseModel
{
    public const string Draft = 'draft';

    public const string Filed = 'filed';

    public const string Refunded = 'refunded';

    protected $table = 'tpc_vst_refund_claims';

    protected function casts(): array
    {
        return [
            'claim_year' => 'integer',
            'due_date' => 'date',
            'gross_income' => 'decimal:2',
            'rate_percent' => 'decimal:2',
            'withheld_amount' => 'decimal:2',
            'refund_amount' => 'decimal:2',
            'claim_deadline' => 'date',
            'filed_at' => 'datetime',
            'refunded_on' => 'date',
            'refunded_amount' => 'decimal:2',
            'form_data' => 'array',
        ];
    }

    public function isOpen(): bool
    {
        return $this->status !== self::Refunded;
    }
}
