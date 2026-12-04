<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\PosTerminal\Domain\Enums\TenderType;

/**
 * One tender of a split payment. `amount` is the value applied to the order (cash: tendered minus change).
 *
 * @property string $pos_order_id
 * @property TenderType $tender_type
 * @property string $amount
 * @property string|null $cash_tendered
 * @property string|null $change_given
 * @property string|null $terminal_transaction_ref
 * @property string|null $gift_card_code
 * @property string|null $loyalty_points_redeemed
 */
final class PosPaymentLine extends BaseEnterpriseModel
{
    protected $table = 'pos_payment_lines';

    protected function casts(): array
    {
        return [
            'tender_type' => TenderType::class,
            'amount' => 'decimal:2',
            'cash_tendered' => 'decimal:2',
            'change_given' => 'decimal:2',
            'loyalty_points_redeemed' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<PosOrder, $this> */
    public function order(): BelongsTo
    {
        return $this->belongsTo(PosOrder::class, 'pos_order_id');
    }
}
