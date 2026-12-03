<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Collection;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Models\CustomFieldDefinition;

/**
 * The active custom field definitions of the company, per entity, read once per request and dropped as soon as a definition is saved, archived or
 * restored: a new field is available to the very next request (and to the rest of the current one) without any restart or cache clearing.
 */
final class CustomFieldCatalog
{
    /** @var array<string, Collection<int, CustomFieldDefinition>> */
    private array $memo = [];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return Collection<int, CustomFieldDefinition> active definitions ordered by position
     */
    public function definitions(CustomFieldEntity $entity): Collection
    {
        $memo = (string) $this->tenantContext->getTenantId().'|'.$entity->value;

        return $this->memo[$memo] ??= CustomFieldDefinition::query()
            ->where('entity_type', $entity->value)
            ->where('is_active', true)
            ->orderBy('position')
            ->orderBy('created_at')
            ->get();
    }

    public function find(CustomFieldEntity $entity, string $key): ?CustomFieldDefinition
    {
        return $this->definitions($entity)->firstWhere('key', $key);
    }

    public function flush(): void
    {
        $this->memo = [];
    }
}
