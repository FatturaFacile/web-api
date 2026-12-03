<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\DangerousGoods\Application\Exceptions\DangerousGoodsException;
use Modules\DangerousGoods\Domain\Services\TunnelCodeResolver;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;
use Modules\DangerousGoods\Models\ProductDangerousProfile;

/**
 * The ADR UN catalogue: the global reference (read-only) plus the entries a company defines for itself (N.O.S. entries, special products).
 */
final class UnCatalogService
{
    private const array FIELDS = [
        'un_number', 'proper_shipping_name_it', 'proper_shipping_name_de', 'proper_shipping_name_fr', 'proper_shipping_name_en', 'hazard_class',
        'classification_code', 'packing_group', 'labels', 'tunnel_restriction_code', 'transport_category', 'quantity_basis', 'lq_max_quantity', 'lq_unit',
        'eq_code', 'special_provisions', 'environmental_hazard', 'requires_technical_name',
    ];

    public function __construct(private readonly TenantContext $tenantContext, private readonly TunnelCodeResolver $tunnels) {}

    /**
     * @param  array<string, mixed>  $filters  q (UN number or name in any language), hazard_class, tunnel_code, packing_group
     */
    public function search(array $filters, int $perPage = 25): LengthAwarePaginator
    {
        $query = AdrUnCatalogEntry::query()->orderBy('un_number')->orderBy('packing_group');

        if (! empty($filters['q'])) {
            $needle = '%'.mb_strtolower(trim((string) $filters['q'])).'%';
            $query->where(static function (Builder $inner) use ($needle): void {
                $inner->whereRaw('LOWER(un_number) LIKE ?', [$needle]);

                foreach (['it', 'de', 'fr', 'en'] as $language) {
                    $inner->orWhereRaw('LOWER(proper_shipping_name_'.$language.') LIKE ?', [$needle]);
                }
            });
        }

        foreach (['hazard_class', 'packing_group'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        $tunnel = $this->tunnels->normalize(isset($filters['tunnel_code']) ? (string) $filters['tunnel_code'] : null);

        if ($tunnel !== null) {
            $query->where('tunnel_restriction_code', '('.$tunnel.')');
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): AdrUnCatalogEntry
    {
        return AdrUnCatalogEntry::query()->find($id) ?? throw DangerousGoodsException::because('CATALOG_ENTRY_NOT_FOUND', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): AdrUnCatalogEntry
    {
        $values = $this->values($data);
        $key = $this->key($values);

        if (AdrUnCatalogEntry::query()->where('catalog_key', $key)->where('tenant_id', $this->tenantContext->getTenantId())->exists()) {
            throw DangerousGoodsException::because('CATALOG_DUPLICATE', ['key' => $key]);
        }

        return AdrUnCatalogEntry::query()->create($values + ['catalog_key' => $key, 'created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): AdrUnCatalogEntry
    {
        $entry = $this->own($id);
        $values = $this->values($data + $entry->only(self::FIELDS));
        $key = $this->key($values);

        $duplicate = AdrUnCatalogEntry::query()->where('catalog_key', $key)->where('tenant_id', $this->tenantContext->getTenantId())->whereKeyNot($entry->id)->exists();

        if ($duplicate) {
            throw DangerousGoodsException::because('CATALOG_DUPLICATE', ['key' => $key]);
        }

        $entry->update($values + ['catalog_key' => $key]);

        return $entry->refresh();
    }

    public function delete(string $id): void
    {
        $entry = $this->own($id);

        if (ProductDangerousProfile::query()->where('adr_un_catalog_id', $entry->id)->exists()) {
            throw DangerousGoodsException::because('CATALOG_ENTRY_IN_USE', ['un_number' => $entry->un_number]);
        }

        $entry->delete();
    }

    /** A global row (no tenant) is reference data and never changes from a company. */
    private function own(string $id): AdrUnCatalogEntry
    {
        $entry = $this->find($id);

        if ($entry->tenant_id === null) {
            throw DangerousGoodsException::because('CATALOG_ENTRY_READ_ONLY', ['un_number' => $entry->un_number], 403);
        }

        return $entry;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function values(array $data): array
    {
        $values = array_intersect_key($data, array_flip(self::FIELDS));
        $code = $this->tunnels->normalize(isset($values['tunnel_restriction_code']) ? (string) $values['tunnel_restriction_code'] : null);
        $values['tunnel_restriction_code'] = $code !== null ? '('.$code.')' : null;
        $values['labels'] = array_values((array) ($values['labels'] ?? []));

        return $values;
    }

    /**
     * @param  array<string, mixed>  $values
     */
    private function key(array $values): string
    {
        return $values['un_number'].'-'.($values['packing_group'] ?? 'X');
    }
}
