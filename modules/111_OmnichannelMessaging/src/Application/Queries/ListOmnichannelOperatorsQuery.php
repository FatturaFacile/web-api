<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Queries;

use App\Models\User;
use App\Services\Tenancy\TenantContext;

/**
 * The active members of the company a thread can be assigned to.
 */
final class ListOmnichannelOperatorsQuery
{
    public function __construct(private readonly TenantContext $tenant) {}

    /**
     * @return list<array{id: string, name: string}>
     */
    public function handle(): array
    {
        return User::query()
            ->whereHas('tenants', fn ($query) => $query->where('tenants.id', $this->tenant->getTenantId())->whereNull('tenant_user.suspended_at'))
            ->orderBy('name')
            ->get(['id', 'name'])
            ->map(static fn (User $user): array => ['id' => (string) $user->id, 'name' => (string) $user->name])
            ->values()
            ->all();
    }
}
