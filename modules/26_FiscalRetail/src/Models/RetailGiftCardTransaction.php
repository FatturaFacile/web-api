<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Models;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * One movement of the balance of a gift card.
 */
final class RetailGiftCardTransaction extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'retail_gift_card_transactions';

    protected $fillable = ['tenant_id', 'gift_card_id', 'type', 'amount', 'balance_after', 'pos_sale_id', 'user_id', 'note'];

    protected function casts(): array
    {
        return ['amount' => 'decimal:2', 'balance_after' => 'decimal:2'];
    }
}
