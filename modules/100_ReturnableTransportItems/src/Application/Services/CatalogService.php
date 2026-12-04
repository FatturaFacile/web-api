<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Domain\ValueObjects\DemurrageTerms;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiDemurrageRule;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

/**
 * Master data of the module: the container types (catalog of returnable asset types) and the customer / tier specific free-days and demurrage rules.
 */
final class CatalogService
{
    public function __construct(private readonly DemurrageTermsService $terms) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginateTypes(array $filters, int $perPage): LengthAwarePaginator
    {
        return RtiContainerType::query()
            ->withCount('units')
            ->when($filters['category'] ?? null, fn ($query, $value) => $query->where('category', $value))
            ->when($filters['tracking_mode'] ?? null, fn ($query, $value) => $query->where('tracking_mode', $value))
            ->when(isset($filters['is_active']), fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
            ->when($filters['search'] ?? null, fn ($query, $value) => $query->where(fn ($inner) => $inner->where('code', 'like', '%'.$value.'%')->orWhere('name', 'like', '%'.$value.'%')))
            ->orderBy('code')
            ->paginate($perPage);
    }

    public function findType(string $id): RtiContainerType
    {
        return RtiContainerType::query()->withCount('units')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createType(array $data): RtiContainerType
    {
        return RtiContainerType::query()->create($this->typeAttributes($data));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateType(string $id, array $data): RtiContainerType
    {
        return DB::transaction(function () use ($id, $data): RtiContainerType {
            $type = RtiContainerType::query()->lockForUpdate()->findOrFail($id);

            if (isset($data['tracking_mode']) && $data['tracking_mode'] !== $type->tracking_mode->value && $this->inUse($type)) {
                throw RtiRuleViolation::because('TYPE_IN_USE', ['container_type' => $type->code]);
            }

            $type->update($this->typeAttributes($data, $type));

            return $type->loadCount('units');
        });
    }

    public function deleteType(string $id): void
    {
        $type = RtiContainerType::query()->findOrFail($id);

        if ($this->inUse($type)) {
            throw RtiRuleViolation::because('TYPE_IN_USE', ['container_type' => $type->code]);
        }

        RtiDemurrageRule::query()->where('rti_container_type_id', $type->getKey())->delete();
        $type->delete();
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginateRules(array $filters, int $perPage): LengthAwarePaginator
    {
        return RtiDemurrageRule::query()
            ->with('type')
            ->when($filters['rti_container_type_id'] ?? null, fn ($query, $value) => $query->where('rti_container_type_id', $value))
            ->when($filters['counterparty_type'] ?? null, fn ($query, $value) => $query->where('counterparty_type', $value))
            ->when($filters['counterparty_id'] ?? null, fn ($query, $value) => $query->where('counterparty_id', $value))
            ->when(isset($filters['is_active']), fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
            ->orderBy('counterparty_type')
            ->orderByDesc('valid_from')
            ->paginate($perPage);
    }

    public function findRule(string $id): RtiDemurrageRule
    {
        return RtiDemurrageRule::query()->with('type')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createRule(array $data): RtiDemurrageRule
    {
        $this->assertRuleWindow($data);
        $rule = RtiDemurrageRule::query()->create($this->ruleAttributes($data));
        $this->terms->flush();

        return $rule->load('type');
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateRule(string $id, array $data): RtiDemurrageRule
    {
        $rule = RtiDemurrageRule::query()->findOrFail($id);
        $this->assertRuleWindow($data + ['valid_from' => $rule->valid_from?->toDateString(), 'valid_to' => $rule->valid_to?->toDateString()]);
        $rule->update($this->ruleAttributes($data, $rule));
        $this->terms->flush();

        return $rule->load('type');
    }

    public function deleteRule(string $id): void
    {
        RtiDemurrageRule::query()->findOrFail($id)->delete();
        $this->terms->flush();
    }

    /**
     * The terms that would apply to a custody opened today (or on the given day): lets the operator see which rule wins.
     *
     * @return array{terms: DemurrageTerms, type: RtiContainerType}
     */
    public function resolveTerms(string $typeId, CounterpartyType $counterpartyType, ?string $counterpartyId, ?string $on = null): array
    {
        $type = RtiContainerType::query()->findOrFail($typeId);

        return ['terms' => $this->terms->termsFor($type, $counterpartyType, $counterpartyId, $on === null ? now() : Carbon::parse($on)), 'type' => $type];
    }

    private function inUse(RtiContainerType $type): bool
    {
        return RtiSerializedUnit::withTrashed()->where('rti_container_type_id', $type->getKey())->exists()
            || RtiCustodyMovement::withTrashed()->where('rti_container_type_id', $type->getKey())->exists()
            || RtiCustodyBalance::query()->where('rti_container_type_id', $type->getKey())->where('quantity_in_custody', '>', 0)->exists();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function typeAttributes(array $data, ?RtiContainerType $current = null): array
    {
        $attributes = $data;

        if (isset($attributes['currency'])) {
            $attributes['currency'] = strtoupper((string) $attributes['currency']);
        }

        if (isset($attributes['pool_provider'])) {
            $attributes['pool_provider'] = strtoupper((string) $attributes['pool_provider']);
        }

        $requiresInspection = (bool) ($attributes['requires_periodic_inspection'] ?? $current->requires_periodic_inspection ?? false);
        $interval = array_key_exists('inspection_interval_months', $attributes) ? $attributes['inspection_interval_months'] : $current?->inspection_interval_months;

        if ($requiresInspection && $interval === null) {
            throw RtiRuleViolation::because('INSPECTION_INTERVAL_REQUIRED');
        }

        if (! $requiresInspection) {
            $attributes['inspection_interval_months'] = null;
        }

        return $attributes;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function ruleAttributes(array $data, ?RtiDemurrageRule $current = null): array
    {
        $attributes = $data;

        if (isset($attributes['currency'])) {
            $attributes['currency'] = strtoupper((string) $attributes['currency']);
        }

        $buyout = array_key_exists('buyout_threshold_days', $attributes) ? $attributes['buyout_threshold_days'] : $current?->buyout_threshold_days;
        $freeDays = (int) ($attributes['free_days'] ?? $current->free_days ?? 0);

        if ($buyout !== null && (int) $buyout <= $freeDays + (int) ($attributes['grace_period_days'] ?? $current->grace_period_days ?? 0)) {
            throw RtiRuleViolation::because('BUYOUT_BEFORE_FREE_DAYS');
        }

        return $attributes;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertRuleWindow(array $data): void
    {
        if (! empty($data['valid_from']) && ! empty($data['valid_to']) && $data['valid_to'] < $data['valid_from']) {
            throw RtiRuleViolation::because('RULE_WINDOW_INVALID');
        }
    }
}
