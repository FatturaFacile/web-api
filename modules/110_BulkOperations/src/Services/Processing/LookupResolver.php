<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;

/**
 * Resolves the human readable references of lookup fields (a category name, a payment term code, a user e-mail) to the id of the record,
 * case-insensitively and within the tenant (the models apply the tenant scope). Results are memoised for the life of the resolver.
 */
final class LookupResolver
{
    /**
     * @var array<string, string|null>
     */
    private array $cache = [];

    public function resolve(BulkFieldDefinition $field, string $value): ?string
    {
        if ($field->lookup === null) {
            return null;
        }

        $needle = mb_strtolower(trim($value));
        $key = $field->lookup['model'].'|'.$field->lookup['match'].'|'.$needle;

        if (array_key_exists($key, $this->cache)) {
            return $this->cache[$key];
        }

        $column = $field->lookup['match'];
        $id = $this->query($field->lookup['model'])
            ->whereRaw('LOWER('.$column.') = ?', [$needle])
            ->value('id');

        return $this->cache[$key] = $id === null ? null : (string) $id;
    }

    /**
     * Reverse lookup (foreign key id => label) used by exports and bulk update previews.
     *
     * @param  list<string>  $ids
     * @return array<string, string>
     */
    public function labels(BulkFieldDefinition $field, array $ids): array
    {
        if ($field->lookup === null || $ids === []) {
            return [];
        }

        return $this->query($field->lookup['model'])
            ->whereIn('id', array_values(array_unique($ids)))
            ->pluck($field->lookup['match'], 'id')
            ->map(static fn (mixed $label): string => (string) $label)
            ->all();
    }

    /**
     * Query over the referenced model. Users are global records: only the members of the active company can be referenced.
     *
     * @param  class-string<Model>  $model
     * @return Builder<Model>
     */
    private function query(string $model): Builder
    {
        $query = $model::query();

        if ($model === User::class) {
            $tenantId = app(TenantContext::class)->getTenantId();
            $query->whereHas('tenants', static fn (Builder $tenants) => $tenants->where('tenants.id', $tenantId));
        }

        return $query;
    }
}
