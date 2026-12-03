<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Collection;

/**
 * Who is told about a breakdown or a low critical stock: the maintenance and management roles of the company plus the named users (the technician on the
 * work order, the responsible of the asset).
 */
final class MaintenanceRecipients
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  list<string|null>  $userIds
     * @return Collection<int, User>
     */
    public function resolve(array $userIds = []): Collection
    {
        $roles = (array) config('eam.notified_roles', []);
        $members = $this->tenantContext->getTenant()?->users()->wherePivotIn('role', $roles)->get() ?? new Collection;
        $named = array_values(array_filter($userIds, static fn (?string $id): bool => $id !== null && $id !== ''));

        if ($named !== []) {
            $members = $members->merge(User::query()->whereIn('id', $named)->get());
        }

        /** @var Collection<int, User> $unique */
        $unique = $members->unique('id')->values();

        return $unique;
    }
}
