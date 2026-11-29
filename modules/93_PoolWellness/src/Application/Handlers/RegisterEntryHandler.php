<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Modules\PoolWellness\Models\RegisterEntry;

/**
 * Entries of the sanitary self-control register that are not water tests.
 */
final class RegisterEntryHandler
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $operatorId): RegisterEntry
    {
        return RegisterEntry::query()->create($data + ['tenant_id' => (string) $this->tenantContext->getTenantId(), 'operator_id' => $operatorId]);
    }
}
