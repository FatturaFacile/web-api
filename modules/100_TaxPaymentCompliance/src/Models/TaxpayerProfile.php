<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Per tenant fiscal identity used by the F24 and by the Swiss installment plans.
 */
final class TaxpayerProfile extends BaseEnterpriseModel
{
    protected $table = 'tpc_taxpayer_profiles';

    protected function casts(): array
    {
        return [
            'overdue_tax_rolls_amount' => 'decimal:2',
        ];
    }
}
