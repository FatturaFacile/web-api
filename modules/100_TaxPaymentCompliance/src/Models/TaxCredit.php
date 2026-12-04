<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Tax credit available for horizontal offset (cassetto crediti tributari): original amount minus the amount already offset.
 *
 * @property CarbonInterface|null $available_from
 * @property CarbonInterface|null $expires_on
 */
final class TaxCredit extends BaseEnterpriseModel
{
    protected $table = 'tpc_tax_credits';

    protected function casts(): array
    {
        return [
            'credit_year' => 'integer',
            'original_amount' => 'decimal:2',
            'used_amount' => 'decimal:2',
            'available_from' => 'date',
            'expires_on' => 'date',
        ];
    }

    public function residual(): string
    {
        return number_format((float) $this->original_amount - (float) $this->used_amount, 2, '.', '');
    }
}
