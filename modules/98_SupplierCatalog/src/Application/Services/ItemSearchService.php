<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\SupplierCatalog\Domain\Services\Gtin;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;
use stdClass;

/**
 * Search of the virtual catalogue. Written for tens of millions of rows: every query is tenant scoped (one partition on PostgreSQL), numeric
 * input goes to the GTIN / part number indexes, text goes to `LOWER(column) LIKE` (served by the pg_trgm GIN indexes), the page is fetched with
 * one extra row instead of a full count, and the total is capped (counting at most CAP + 1 rows).
 */
final class ItemSearchService
{
    public const int CAP = 10000;

    private const array COLUMNS = [
        'i.id', 'i.supplier_id', 's.company_name as supplier_name', 'i.supplier_sku', 'i.manufacturer_code', 'i.manufacturer_name', 'i.ean_gtin',
        'i.etim_class_code', 'i.merchandise_group_code', 'i.short_description', 'i.unit_of_measure', 'i.price_unit_multiplier', 'i.list_price',
        'i.net_price_cached', 'i.currency', 'i.applied_discount_1', 'i.applied_discount_2', 'i.applied_discount_3', 'i.discount_family_code',
        'i.moq', 'i.order_multiple', 'i.lead_time_days', 'i.availability_status', 'i.promoted_product_id', 'i.valid_until', 'i.last_imported_at',
    ];

    /**
     * @param  array<string, mixed>  $filters
     * @return array{items: Collection<int, stdClass>, page: int, per_page: int, has_more: bool, total: int, total_capped: bool}
     */
    public function search(string $tenantId, array $filters, int $page, int $perPage): array
    {
        $page = max(1, $page);
        $perPage = max(1, min(100, $perPage));
        $query = $this->filtered($tenantId, $filters);

        $rows = (clone $query)->select(self::COLUMNS)->orderByDesc('i.id')->offset(($page - 1) * $perPage)->limit($perPage + 1)->get();
        $hasMore = $rows->count() > $perPage;
        $items = $rows->take($perPage)->values();

        $counted = DB::query()->fromSub((clone $query)->selectRaw('1 as one')->limit(self::CAP + 1), 'capped')->count();

        return [
            'items' => $items,
            'page' => $page,
            'per_page' => $perPage,
            'has_more' => $hasMore,
            'total' => min($counted, self::CAP),
            'total_capped' => $counted > self::CAP,
        ];
    }

    /**
     * ETIM classes, merchandise groups and suppliers of the current result, each counted with the other filters but not its own.
     *
     * @param  array<string, mixed>  $filters
     * @return array{etim_classes: list<array{code: string, count: int}>, merchandise_groups: list<array{code: string, count: int}>, suppliers: list<array{id: string, name: string, count: int}>}
     */
    public function facets(string $tenantId, array $filters): array
    {
        return Cache::remember('supplier_catalog.facets.'.$tenantId.'.'.md5((string) json_encode($filters)), 60, function () use ($tenantId, $filters): array {
            $classes = $this->filtered($tenantId, $filters, ['etim_class'])->whereNotNull('i.etim_class_code')->groupBy('i.etim_class_code')
                ->orderByRaw('COUNT(*) DESC')->limit(50)->selectRaw('i.etim_class_code as code, COUNT(*) as total')->get();
            $groups = $this->filtered($tenantId, $filters, ['merchandise_group'])->whereNotNull('i.merchandise_group_code')->groupBy('i.merchandise_group_code')
                ->orderByRaw('COUNT(*) DESC')->limit(50)->selectRaw('i.merchandise_group_code as code, COUNT(*) as total')->get();
            $suppliers = $this->filtered($tenantId, $filters, ['supplier_id'])->groupBy('i.supplier_id', 's.company_name')
                ->orderByRaw('COUNT(*) DESC')->limit(100)->selectRaw('i.supplier_id as id, s.company_name as name, COUNT(*) as total')->get();

            return [
                'etim_classes' => $classes->map(static fn (object $row): array => ['code' => (string) $row->code, 'count' => (int) $row->total])->all(),
                'merchandise_groups' => $groups->map(static fn (object $row): array => ['code' => (string) $row->code, 'count' => (int) $row->total])->all(),
                'suppliers' => $suppliers->map(static fn (object $row): array => ['id' => (string) $row->id, 'name' => (string) $row->name, 'count' => (int) $row->total])->all(),
            ];
        });
    }

    /**
     * @param  array<string, mixed>  $filters
     * @param  list<string>  $except  filters to leave out (facet counting)
     */
    public function filtered(string $tenantId, array $filters, array $except = []): Builder
    {
        $query = DB::table('external_catalog_items as i')
            ->join('suppliers as s', 's.id', '=', 'i.supplier_id')
            ->where('i.tenant_id', $tenantId)
            ->whereNull('i.deleted_at');

        $text = trim((string) ($filters['q'] ?? ''));

        if ($text !== '') {
            $this->text($query, $text);
        }

        foreach (['ean_gtin' => 'ean', 'manufacturer_code' => 'mpn'] as $filter => $kind) {
            $value = trim((string) ($filters[$filter] ?? ''));

            if ($value === '') {
                continue;
            }

            if ($kind === 'ean') {
                $query->whereIn('i.ean_gtin', Gtin::variants($value) ?: ['-']);
            } else {
                $query->where('i.mpn_key', TextNormalizer::mpnKey($value) ?? '-');
            }
        }

        $suppliers = array_filter((array) ($filters['supplier_id'] ?? []), static fn (mixed $id): bool => is_string($id) && $id !== '');

        if ($suppliers !== [] && ! in_array('supplier_id', $except, true)) {
            $query->whereIn('i.supplier_id', $suppliers);
        }

        if (! empty($filters['etim_class']) && ! in_array('etim_class', $except, true)) {
            $query->where('i.etim_class_code', (string) $filters['etim_class']);
        }

        if (! empty($filters['merchandise_group']) && ! in_array('merchandise_group', $except, true)) {
            $query->where('i.merchandise_group_code', (string) $filters['merchandise_group']);
        }

        if (! empty($filters['availability_status'])) {
            $query->where('i.availability_status', (string) $filters['availability_status']);
        }

        if (isset($filters['promoted']) && $filters['promoted'] !== '') {
            if (filter_var($filters['promoted'], FILTER_VALIDATE_BOOLEAN)) {
                $query->whereNotNull('i.promoted_product_id');
            } else {
                $query->whereNull('i.promoted_product_id');
            }
        }

        if (isset($filters['price_min']) && is_numeric($filters['price_min'])) {
            $query->where('i.net_price_cached', '>=', (float) $filters['price_min']);
        }

        if (isset($filters['price_max']) && is_numeric($filters['price_max'])) {
            $query->where('i.net_price_cached', '<=', (float) $filters['price_max']);
        }

        return $query;
    }

    /**
     * A numeric term is a GTIN or a part number (indexed lookups); words must all appear in the description, part number or SKU.
     */
    private function text(Builder $query, string $text): void
    {
        $digits = preg_replace('/\D+/', '', $text) ?? '';

        if (strlen($digits) >= 8 && strlen($digits) <= 14 && $digits === str_replace([' ', '-'], '', $text)) {
            $query->where(static fn (Builder $inner) => $inner->whereIn('i.ean_gtin', Gtin::variants($digits) ?: ['-'])
                ->orWhere('i.mpn_key', $digits)
                ->orWhere('i.supplier_sku', $text));

            return;
        }

        $tokens = array_slice(array_values(array_filter(preg_split('/\s+/', mb_strtolower(str_replace(['%', '_', '\\'], ' ', $text))) ?: [])), 0, 5);

        foreach ($tokens as $token) {
            $like = '%'.$token.'%';
            $key = TextNormalizer::mpnKey($token);

            $query->where(static function (Builder $inner) use ($like, $key): void {
                $inner->whereRaw('LOWER(i.short_description) LIKE ?', [$like])
                    ->orWhereRaw('LOWER(i.manufacturer_code) LIKE ?', [$like])
                    ->orWhereRaw('LOWER(i.supplier_sku) LIKE ?', [$like]);

                if ($key !== null) {
                    $inner->orWhere('i.mpn_key', $key);
                }
            });
        }
    }
}
