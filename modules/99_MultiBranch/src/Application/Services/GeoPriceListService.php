<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\MultiBranch\Domain\Enums\SurchargeType;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\Services\GeoZoneMatcher;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\GeographicPriceListItemOverride;
use Modules\MultiBranch\Models\GeographicRegionalPriceList;

/**
 * Geographic / regional price lists (cantons, Italian regions and provinces, countries, emitting branches) with their item overrides.
 */
final class GeoPriceListService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly BranchDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, GeographicRegionalPriceList>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return GeographicRegionalPriceList::query()
            ->withCount('overrides')
            ->when(isset($filters['is_active']), static fn (Builder $query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(isset($filters['currency_code']), static fn (Builder $query) => $query->where('currency_code', $filters['currency_code']))
            ->when(isset($filters['search']) && $filters['search'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term]));
            })
            ->orderBy('priority')
            ->orderBy('code')
            ->paginate($perPage);
    }

    public function find(string $id): GeographicRegionalPriceList
    {
        return GeographicRegionalPriceList::query()->with('overrides')->withCount('overrides')->find($id)
            ?? throw MultiBranchRuleViolation::because('price_list_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): GeographicRegionalPriceList
    {
        $data = $this->normalize($data);
        $this->assertValid($data);

        return DB::transaction(function () use ($data, $userId): GeographicRegionalPriceList {
            $overrides = $data['overrides'] ?? [];
            unset($data['overrides']);

            $list = GeographicRegionalPriceList::create($data + ['tenant_id' => $this->tenantContext->getTenantId(), 'created_by' => $userId]);
            $this->replaceOverrides($list, $overrides);

            return $this->find((string) $list->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): GeographicRegionalPriceList
    {
        $list = $this->find($id);
        $data = $this->normalize($data);
        $this->assertValid(array_merge($list->attributesToArray(), $data));

        return DB::transaction(function () use ($list, $data, $id): GeographicRegionalPriceList {
            $overrides = $data['overrides'] ?? null;
            unset($data['overrides']);

            $list->update($data);

            if ($overrides !== null) {
                $this->replaceOverrides($list, $overrides);
            }

            return $this->find($id);
        });
    }

    public function delete(string $id): void
    {
        $list = $this->find($id);

        if (CompanyBranchLocation::query()->where('default_geo_price_list_id', $id)->exists()) {
            throw MultiBranchRuleViolation::because('price_list_in_use', [], 409);
        }

        DB::transaction(function () use ($list): void {
            $list->overrides()->delete();
            $list->delete();
        });
    }

    /**
     * Replaces the item overrides of a list.
     *
     * @param  list<array{product_id: string, override_unit_price: float|int|string, min_quantity?: float|int|string|null}>  $overrides
     */
    public function syncOverrides(string $id, array $overrides): GeographicRegionalPriceList
    {
        $list = $this->find($id);
        DB::transaction(fn () => $this->replaceOverrides($list, $overrides));

        return $this->find($id);
    }

    /**
     * @param  list<array{product_id: string, override_unit_price: float|int|string, min_quantity?: float|int|string|null}>  $overrides
     */
    private function replaceOverrides(GeographicRegionalPriceList $list, array $overrides): void
    {
        $list->overrides()->forceDelete();
        $seen = [];

        foreach ($overrides as $row) {
            $minimum = (float) ($row['min_quantity'] ?? 1);
            $key = $row['product_id'].'|'.$minimum;

            if (isset($seen[$key])) {
                throw ValidationException::withMessages(['overrides' => [$this->dictionary->text(auth()->user()->locale ?? app()->getLocale(), 'BRANCH.ERR.override_duplicate')]]);
            }

            $seen[$key] = true;
            GeographicPriceListItemOverride::create([
                'tenant_id' => $this->tenantContext->getTenantId(),
                'geo_price_list_id' => $list->id,
                'product_id' => $row['product_id'],
                'override_unit_price' => round((float) $row['override_unit_price'], 4),
                'min_quantity' => $minimum,
            ]);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function normalize(array $data): array
    {
        if (isset($data['code']) && is_string($data['code'])) {
            $data['code'] = strtoupper(trim($data['code']));
        }

        if (isset($data['currency_code']) && is_string($data['currency_code'])) {
            $data['currency_code'] = strtoupper($data['currency_code']);
        }

        if (array_key_exists('region_canton_or_branch_list', $data)) {
            $data['region_canton_or_branch_list'] = GeoZoneMatcher::normalize(is_array($data['region_canton_or_branch_list']) ? $data['region_canton_or_branch_list'] : null);
        }

        return $data;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertValid(array $data): void
    {
        $locale = auth()->user()->locale ?? app()->getLocale();
        $errors = [];
        $rawType = $data['transport_zone_surcharge_type'] ?? 'Fixed';
        $type = $rawType instanceof SurchargeType ? $rawType : SurchargeType::tryFrom((string) $rawType);

        if ($type === SurchargeType::PerWeightTier && ($data['transport_zone_weight_tiers'] ?? []) === []) {
            $errors['transport_zone_weight_tiers'][] = $this->dictionary->text($locale, 'BRANCH.ERR.weight_tiers_required');
        }

        if ($type === SurchargeType::Percentage && ((float) ($data['transport_zone_surcharge_value'] ?? 0) < 0 || (float) ($data['transport_zone_surcharge_value'] ?? 0) > 100)) {
            $errors['transport_zone_surcharge_value'][] = $this->dictionary->text($locale, 'BRANCH.ERR.surcharge_percentage_invalid');
        }

        $from = $data['valid_from'] ?? null;
        $to = $data['valid_to'] ?? null;

        if ($from !== null && $to !== null && substr((string) $to, 0, 10) < substr((string) $from, 0, 10)) {
            $errors['valid_to'][] = $this->dictionary->text($locale, 'BRANCH.ERR.validity_window_invalid');
        }

        if ($errors !== []) {
            throw ValidationException::withMessages($errors);
        }
    }
}
