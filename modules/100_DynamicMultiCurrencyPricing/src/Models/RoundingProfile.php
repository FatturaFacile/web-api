<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingStrategy;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\RoundingSpec;

/**
 * Rounding profile: how the calculated price of a currency price list becomes a commercial price. A row without tenant is a shipped default
 * profile (read-only); a row with a tenant is that company's own profile.
 *
 * @property string $code
 * @property string|null $name_key
 * @property string|null $name
 * @property string $currency_code
 * @property RoundingStrategy $strategy
 * @property RoundingDirection $direction
 * @property string|null $step_value
 * @property int $decimal_places
 * @property list<array<string, mixed>>|null $price_tiers
 * @property bool $is_default
 * @property bool $is_active
 */
final class RoundingProfile extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'rounding_profiles';

    protected function casts(): array
    {
        return [
            'strategy' => RoundingStrategy::class,
            'direction' => RoundingDirection::class,
            'step_value' => 'decimal:4',
            'decimal_places' => 'integer',
            'price_tiers' => 'array',
            'is_default' => 'boolean',
            'is_active' => 'boolean',
        ];
    }

    public function spec(): RoundingSpec
    {
        return new RoundingSpec(
            $this->strategy,
            $this->direction,
            $this->step_value === null ? null : (string) $this->step_value,
            (int) $this->decimal_places,
            $this->price_tiers ?? [],
        );
    }

    public function isGlobal(): bool
    {
        return $this->tenant_id === null;
    }
}
