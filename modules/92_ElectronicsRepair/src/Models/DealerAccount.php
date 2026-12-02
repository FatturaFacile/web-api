<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\ElectronicsRepair\Domain\Enums\PriceTier;

/**
 * Partner repair shop that sends Level 3 board repairs (CPU reballing, Tristar / Hydra IC, NAND data recovery) and is billed once a month.
 *
 * @property string $name
 * @property string|null $vat_number
 * @property string|null $email
 * @property string|null $phone
 * @property PriceTier $price_tier
 * @property string $discount_percent
 * @property string $currency
 * @property bool $is_active
 * @property string|null $notes
 */
final class DealerAccount extends BaseEnterpriseModel
{
    protected $table = 'erepair_b2b_dealer_accounts';

    /**
     * Mirrors the column defaults so a freshly created dealer serializes without a reload.
     *
     * @var array<string, mixed>
     */
    protected $attributes = [
        'price_tier' => 'STANDARD',
        'discount_percent' => 0,
        'currency' => 'EUR',
        'is_active' => true,
    ];

    protected function casts(): array
    {
        return [
            'price_tier' => PriceTier::class,
            'discount_percent' => 'decimal:2',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<DealerOrder, $this>
     */
    public function orders(): HasMany
    {
        return $this->hasMany(DealerOrder::class, 'dealer_account_id');
    }
}
