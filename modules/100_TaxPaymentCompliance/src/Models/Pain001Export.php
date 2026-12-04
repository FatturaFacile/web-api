<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Stored ISO 20022 pain.001 payment order generated from Swiss tax installments.
 */
final class Pain001Export extends BaseEnterpriseModel
{
    protected $table = 'tpc_pain001_exports';

    protected function casts(): array
    {
        return [
            'transactions_count' => 'integer',
            'control_sum' => 'decimal:2',
            'installment_ids' => 'array',
        ];
    }
}
