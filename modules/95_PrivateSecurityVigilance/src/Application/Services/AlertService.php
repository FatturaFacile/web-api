<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertSeverity;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertType;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Models\OperationalAlert;

/**
 * The alert feed of the central operations room: man-down emergencies, missed checkpoints, out of sequence scans, SLA breaches, blocked assignments and
 * expiring credentials. An alert carries a dedupe key so a scheduled evaluation never raises the same event twice.
 */
final class AlertService
{
    public const string MODULE_CODE = 'MODULE_282_PRIVATE_SECURITY';

    public function __construct(private readonly TenantContext $tenant, private readonly AuditLedgerInterface $audit) {}

    /**
     * @param  array<string, mixed>  $context
     */
    public function raise(
        AlertType $type,
        AlertSeverity $severity,
        string $titleKey,
        ?string $message,
        array $context,
        ?string $referenceType,
        ?string $referenceId,
        ?string $dedupeKey = null,
    ): OperationalAlert {
        $tenantId = (string) $this->tenant->getTenantId();

        if ($dedupeKey !== null) {
            $existing = OperationalAlert::query()->where('dedupe_key', $dedupeKey)->first();

            if ($existing !== null) {
                return $existing;
            }
        }

        return OperationalAlert::query()->create([
            'tenant_id' => $tenantId,
            'alert_type' => $type->value,
            'severity' => $severity->value,
            'title_key' => $titleKey,
            'message' => $message,
            'context' => $context === [] ? null : $context,
            'reference_type' => $referenceType,
            'reference_id' => $referenceId,
            'dedupe_key' => $dedupeKey,
        ]);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, OperationalAlert>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        return OperationalAlert::query()
            ->when(isset($filters['alert_type']), static fn ($query) => $query->where('alert_type', (string) $filters['alert_type']))
            ->when(isset($filters['severity']), static fn ($query) => $query->where('severity', (string) $filters['severity']))
            ->when(($filters['status'] ?? null) === 'open', static fn ($query) => $query->whereNull('acknowledged_at'))
            ->when(($filters['status'] ?? null) === 'acknowledged', static fn ($query) => $query->whereNotNull('acknowledged_at'))
            ->orderByRaw("CASE severity WHEN 'critical' THEN 0 WHEN 'high' THEN 1 ELSE 2 END")
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @throws PrivateSecurityException alert_not_found, alert_already_acknowledged
     */
    public function acknowledge(string $id, ?string $userId, ?string $notes): OperationalAlert
    {
        $alert = OperationalAlert::query()->find($id) ?? throw PrivateSecurityException::because('alert_not_found', [], 404);

        if ($alert->acknowledged_at !== null) {
            throw PrivateSecurityException::because('alert_already_acknowledged', [], 409);
        }

        $alert->forceFill(['acknowledged_by' => $userId, 'acknowledged_at' => now(), 'resolution_notes' => $notes])->save();
        $this->audit->record('ALERT_ACKNOWLEDGED', $alert, null, ['acknowledged_by' => $userId, 'resolution_notes' => $notes], self::MODULE_CODE);

        return $alert;
    }

    /**
     * Closes the open alerts of one referenced record (e.g. the man-down alert of a shift acknowledged on the shift itself).
     */
    public function resolveFor(string $referenceType, string $referenceId, AlertType $type, ?string $userId, ?string $notes): void
    {
        OperationalAlert::query()
            ->where('reference_type', $referenceType)->where('reference_id', $referenceId)->where('alert_type', $type->value)->whereNull('acknowledged_at')
            ->get()
            ->each(static fn (OperationalAlert $alert) => $alert->forceFill(['acknowledged_by' => $userId, 'acknowledged_at' => now(), 'resolution_notes' => $notes])->save());
    }
}
