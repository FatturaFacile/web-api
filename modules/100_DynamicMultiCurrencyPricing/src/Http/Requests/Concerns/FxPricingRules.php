<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PricingCurrency;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingStrategy;

/**
 * Shared validation building blocks of the dynamic pricing requests: references stay inside the active company (rounding profiles also accept the
 * shipped global ones) and the amounts are plain decimals.
 */
trait FxPricingRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }

    protected function roundingProfile(): Exists
    {
        $tenantId = $this->tenantId();

        return Rule::exists('rounding_profiles', 'id')
            ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->whereNull('deleted_at');
    }

    /**
     * Rules of the rounding definition (stored profile or the profile typed in the live tester).
     *
     * @return array<string, mixed>
     */
    protected function roundingDefinitionRules(): array
    {
        return [
            'strategy' => ['required', Rule::enum(RoundingStrategy::class)],
            'direction' => ['nullable', Rule::enum(RoundingDirection::class)],
            'step_value' => ['nullable', 'required_if:strategy,CUSTOM_STEP', 'numeric', 'gt:0', 'max:100000'],
            'decimal_places' => ['nullable', 'integer', 'min:0', 'max:6'],
            'price_tiers' => ['nullable', 'array', 'max:12'],
            'price_tiers.*.from' => ['nullable', 'numeric', 'min:0'],
            'price_tiers.*.to' => ['nullable', 'numeric', 'min:0'],
            'price_tiers.*.strategy' => ['required', Rule::enum(RoundingStrategy::class)],
            'price_tiers.*.step_value' => ['nullable', 'numeric', 'gt:0', 'max:100000'],
            'price_tiers.*.decimal_places' => ['nullable', 'integer', 'min:0', 'max:6'],
            'price_tiers.*.direction' => ['nullable', Rule::enum(RoundingDirection::class)],
        ];
    }

    /**
     * @return list<string>
     */
    protected function currencies(): array
    {
        return PricingCurrency::values();
    }
}
