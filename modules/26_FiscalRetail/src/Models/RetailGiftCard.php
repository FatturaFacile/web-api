<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Models;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A gift card, voucher or store credit: a prepaid balance redeemed as a payment method at the till.
 *
 * @property Carbon|null $expires_at
 */
final class RetailGiftCard extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'retail_gift_cards';

    protected $fillable = ['tenant_id', 'code', 'type', 'initial_amount', 'balance', 'currency', 'status', 'contact_id', 'expires_at', 'issued_pos_sale_id', 'source_return_id'];

    protected function casts(): array
    {
        return ['initial_amount' => 'decimal:2', 'balance' => 'decimal:2', 'expires_at' => 'datetime'];
    }

    public const array Types = ['gift_card', 'voucher', 'store_credit'];

    /**
     * @return HasMany<RetailGiftCardTransaction, $this>
     */
    public function transactions(): HasMany
    {
        return $this->hasMany(RetailGiftCardTransaction::class, 'gift_card_id');
    }
}
