<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

/**
 * Authenticates a kiosk or hardware terminal by the secret of its site ("<site id>.<secret>" in the X-Terminal-Token header) and puts the request
 * in the company of the site. The secret is compared with the stored SHA-256 digest in constant time.
 */
final class TerminalAuthenticator
{
    public function __construct(private readonly TenantContext $tenants) {}

    /**
     * @throws AttendanceException terminal_unauthorized
     */
    public function authenticate(?string $token): VirtualGeofenceSite
    {
        $unauthorized = AttendanceException::because('terminal_unauthorized', [], 401);

        if ($token === null || ! str_contains($token, '.')) {
            throw $unauthorized;
        }

        [$siteId, $secret] = explode('.', $token, 2);
        $site = VirtualGeofenceSite::withoutGlobalScopes()->whereNull('deleted_at')->find($siteId);

        if (! $site instanceof VirtualGeofenceSite || ! $site->is_active || $site->kiosk_terminal_token === null || $secret === '' || ! hash_equals($site->kiosk_terminal_token, hash('sha256', $secret))) {
            throw $unauthorized;
        }

        $tenant = Tenant::query()->find($site->tenant_id);

        if (! $tenant instanceof Tenant) {
            throw $unauthorized;
        }

        $this->tenants->setTenant($tenant);

        return $site;
    }
}
