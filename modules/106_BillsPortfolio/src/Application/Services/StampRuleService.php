<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Arr;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Domain\Services\StampDutyCalculator;
use Modules\BillsPortfolio\Models\StampRule;

/**
 * Stamp duty of the bills: the rule of the country of the company for the instrument (a company rule wins over the seeded global one), the statutory
 * amount, and the compliance of the duty declared on the instrument. Cheques owe no stamp duty.
 */
final class StampRuleService
{
    private const array FIELDS = ['country', 'effect_type', 'rate_per_mille', 'rounding_unit', 'min_amount', 'valid_from', 'valid_to', 'is_active', 'legal_reference'];

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function country(): string
    {
        $country = $this->tenantContext->getTenant()?->country;

        return strtoupper(is_string($country) && $country !== '' ? $country : (string) config('bills_portfolio.default_country', 'IT'));
    }

    public function ruleFor(EffectType $type, string $date, ?string $country = null): ?StampRule
    {
        if (! $type->bearsStampDuty()) {
            return null;
        }

        return StampRule::query()
            ->where('country', strtoupper($country ?? $this->country()))
            ->where('effect_type', $type->value)
            ->where('is_active', true)
            ->get()
            ->filter(static fn (StampRule $rule): bool => $rule->isValidOn($date))
            ->sortBy(static fn (StampRule $rule): int => $rule->tenant_id === null ? 1 : 0)
            ->first();
    }

    /**
     * @return array{country: string, rate_per_mille: string, rounding_unit: string, expected: string, declared: string|null, status: string, shortfall: string, rule_id: string|null}
     */
    public function assess(EffectType $type, string $amount, ?string $declared, string $date, ?string $country = null): array
    {
        $rule = $this->ruleFor($type, $date, $country);
        $rate = $rule !== null ? (string) $rule->rate_per_mille : '0.000';
        $unit = $rule !== null ? (string) $rule->rounding_unit : '0.00';
        $expected = $rule !== null ? StampDutyCalculator::expected($amount, $rate, $unit, (string) $rule->min_amount) : '0.00';
        $declaredAmount = $declared === null ? null : Money::norm($declared);

        return [
            'country' => strtoupper($country ?? $this->country()),
            'rate_per_mille' => $rate,
            'rounding_unit' => $unit,
            'expected' => $expected,
            'declared' => $declaredAmount,
            'status' => StampDutyCalculator::assess($expected, $declaredAmount)->value,
            'shortfall' => StampDutyCalculator::shortfall($expected, $declaredAmount),
            'rule_id' => $rule?->id,
        ];
    }

    /**
     * @return list<StampRule>
     */
    public function all(): array
    {
        return StampRule::query()->orderBy('country')->orderBy('effect_type')->get()->all();
    }

    public function find(string $id): StampRule
    {
        return StampRule::query()->find($id) ?? throw PortfolioException::because('stamp_rule_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): StampRule
    {
        $tenantId = (string) $this->tenantContext->getTenantId();

        return StampRule::query()->create(Arr::only($data, self::FIELDS) + ['tenant_id' => $tenantId, 'company_id' => $tenantId, 'created_by' => $userId])->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): StampRule
    {
        $rule = $this->find($id);

        if ($rule->tenant_id === null) {
            throw PortfolioException::because('global_rule_read_only', [], 403);
        }

        $rule->fill(Arr::only($data, self::FIELDS) + ['updated_by' => $userId])->save();

        return $rule->refresh();
    }
}
