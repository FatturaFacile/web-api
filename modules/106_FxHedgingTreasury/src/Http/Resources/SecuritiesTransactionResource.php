<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\SecuritiesTransaction;

/**
 * Securities ledger movement.
 *
 * @mixin SecuritiesTransaction
 */
final class SecuritiesTransactionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'holding_id' => $this->holding_id,
            'transaction_type' => $this->transaction_type->value,
            'trade_date' => $this->trade_date->toDateString(),
            'quantity' => $this->quantity,
            'price' => $this->price,
            'gross_amount' => $this->gross_amount,
            'fees' => $this->fees,
            'accrued_interest' => $this->accrued_interest,
            'withholding_tax' => $this->withholding_tax,
            'net_amount' => $this->net_amount,
            'realized_pnl' => $this->realized_pnl,
            'notes' => $this->notes,
        ];
    }
}
