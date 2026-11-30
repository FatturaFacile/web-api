<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use Illuminate\Support\Facades\Log;
use Modules\Platform\Services\TenantNotifier;
use Throwable;

/**
 * Adapter to the Notification & Alert Engine (Mod 008): a brute-force burst or an impossible travel is reported at once to the owners and administrators
 * of the tenant (the CISO and the DPO are among them), in the category `security`.
 */
final class SecurityAlertNotifier
{
    public function __construct(private readonly TenantNotifier $notifier) {}

    /**
     * @param  array<string, scalar|null>  $replace
     */
    public function alert(?string $tenantId, string $translationKey, array $replace): void
    {
        if ($tenantId === null) {
            Log::warning('siem.alert.no_tenant', ['key' => $translationKey] + $replace);

            return;
        }

        try {
            $this->notifier->notify(
                $tenantId,
                'security',
                (string) __("siem_access_logs.alerts.{$translationKey}.title", $replace),
                (string) __("siem_access_logs.alerts.{$translationKey}.body", $replace),
                '/security/sessions-logs',
            );
        } catch (Throwable $e) {
            report($e);
        }
    }
}
