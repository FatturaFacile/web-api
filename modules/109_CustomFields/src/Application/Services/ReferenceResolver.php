<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Facades\DB;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;

/**
 * Lookups behind the entity reference fields: existence check inside the company, display label of a referenced record and the autocomplete search used
 * by the form renderer. Targets are the five custom field entities and the users of the company.
 */
final class ReferenceResolver
{
    public const string TARGET_USER = 'user';

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return list<string>
     */
    public static function targets(): array
    {
        return [...CustomFieldEntity::values(), self::TARGET_USER];
    }

    /**
     * True when the record exists, is not deleted and belongs to the active company (a member for a user target).
     */
    public function exists(string $target, string $id): bool
    {
        $tenantId = $this->tenantContext->getTenantId();

        if ($tenantId === null || preg_match('/^[0-9a-fA-F-]{36}$/', $id) !== 1) {
            return false;
        }

        if ($target === self::TARGET_USER) {
            return DB::table('tenant_user')->where('tenant_id', $tenantId)->where('user_id', $id)->exists();
        }

        $entity = CustomFieldEntity::tryFrom($target);

        return $entity !== null && DB::table($entity->table())
            ->where('id', $id)
            ->where('tenant_id', $tenantId)
            ->whereNull('deleted_at')
            ->exists();
    }

    /**
     * @param  list<string>  $ids
     * @return array<string, string> label by id (ids that no longer resolve are left out)
     */
    public function labels(string $target, array $ids): array
    {
        if ($ids === []) {
            return [];
        }

        $labels = [];

        foreach ($this->query($target)->whereKey($ids)->get() as $record) {
            $labels[(string) $record->getKey()] = $this->label($target, $record);
        }

        return $labels;
    }

    /**
     * @return list<array{id: string, label: string}>
     */
    public function search(string $target, string $term, int $limit = 20): array
    {
        $query = $this->query($target);
        $columns = $this->labelColumns($target);
        $needle = '%'.mb_strtolower(addcslashes($term, '%_\\')).'%';

        if ($term !== '') {
            $query->where(function ($inner) use ($columns, $needle): void {
                foreach ($columns as $column) {
                    $inner->orWhereRaw('LOWER('.$inner->getGrammar()->wrap($column).') LIKE ?', [$needle]);
                }
            });
        }

        $results = [];

        foreach ($query->orderBy($columns[0])->limit(max(1, min(50, $limit)))->get() as $record) {
            $results[] = ['id' => (string) $record->getKey(), 'label' => $this->label($target, $record)];
        }

        return $results;
    }

    /**
     * @return Builder<*>
     */
    private function query(string $target): Builder
    {
        if ($target === self::TARGET_USER) {
            return User::query()->whereIn('id', DB::table('tenant_user')->where('tenant_id', $this->tenantContext->getTenantId())->select('user_id'));
        }

        $entity = CustomFieldEntity::from($target);
        $class = $entity->modelClass();

        return $class::query();
    }

    /**
     * @return list<string>
     */
    private function labelColumns(string $target): array
    {
        return $target === self::TARGET_USER ? ['name', 'email'] : CustomFieldEntity::from($target)->labelColumns();
    }

    private function label(string $target, Model $record): string
    {
        $parts = [];

        foreach ($this->labelColumns($target) as $column) {
            $value = trim((string) $record->getAttribute($column));

            if ($value !== '') {
                $parts[] = $value;
            }
        }

        // The customer shows its company name, or first and last name; products show "SKU name".
        if ($target === CustomFieldEntity::Customer->value && $parts !== [] && trim((string) $record->getAttribute('company_name')) !== '') {
            return trim((string) $record->getAttribute('company_name'));
        }

        return $parts === [] ? (string) $record->getKey() : implode($target === CustomFieldEntity::Customer->value ? ' ' : ' - ', $target === self::TARGET_USER ? [$parts[0]] : $parts);
    }
}
