<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One row of a section of the F24 (codice tributo, ente, rateazione, anno, debit / compensated credit).
 */
final class F24TaxLine extends BaseEnterpriseModel
{
    protected $table = 'tpc_f24_lines';

    protected function casts(): array
    {
        return [
            'debit_amount' => 'decimal:2',
            'credit_amount' => 'decimal:2',
            'position' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<ItalianF24TaxDelegation, $this>
     */
    public function delegation(): BelongsTo
    {
        return $this->belongsTo(ItalianF24TaxDelegation::class, 'f24_id');
    }
}
