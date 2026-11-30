<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\Notification;
use Modules\SoftwareMspOperations\Notifications\MspAlertNotification;

/**
 * Sends the alerts of the MSP operations to the users of the active company that hold one of the alert roles.
 */
final class MspNotifier
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, scalar|null>  $params
     * @param  array<string, mixed>  $context
     */
    public function notify(string $type, array $params = [], array $context = []): int
    {
        $tenantId = $this->tenantContext->getTenantId();

        if ($tenantId === null) {
            return 0;
        }

        $users = User::query()
            ->whereHas('tenants', fn (Builder $query) => $query
                ->where('tenants.id', $tenantId)
                ->whereIn('tenant_user.role', (array) config('msp_operations.alert_roles')))
            ->get();

        if ($users->isEmpty()) {
            return 0;
        }

        Notification::send($users, new MspAlertNotification($type, $params, $context));

        return $users->count();
    }
}
