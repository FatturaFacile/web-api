<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\ComplianceScope;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Models\ComplianceOverride;
use Modules\SupplierPortal\Support\InTenant;

/**
 * Emergency overrides of the compliance block. Granting needs a reason and an expiry date (within the configured
 * maximum); every grant, revocation and use is on the audit ledger. An override of another company, a revoked one or an
 * expired one never covers anything.
 */
final readonly class ComplianceOverrideService
{
    public function __construct(private SupplierPortalLedger $ledger) {}

    /**
     * @throws SupplierQualificationException
     */
    public function grant(string $tenantId, Supplier $supplier, ComplianceScope $scope, string $reason, CarbonImmutable $expiresAt, string $userId): ComplianceOverride
    {
        $reason = trim($reason);

        if ($reason === '') {
            throw SupplierQualificationException::invalid('override_reason_required');
        }

        $maxDays = (int) config('supplier_qualification.override_max_days');

        if ($expiresAt->lessThanOrEqualTo(now())) {
            throw SupplierQualificationException::invalid('override_expiry_in_past');
        }

        if ($expiresAt->greaterThan(now()->addDays($maxDays))) {
            throw SupplierQualificationException::invalid('override_expiry_too_far', ['days' => $maxDays]);
        }

        return DB::transaction(function () use ($tenantId, $supplier, $scope, $reason, $expiresAt, $userId): ComplianceOverride {
            $override = ComplianceOverride::create([
                'tenant_id' => $tenantId,
                'supplier_id' => $supplier->id,
                'scope' => $scope->value,
                'reason' => $reason,
                'granted_by' => $userId,
                'granted_at' => now(),
                'expires_at' => $expiresAt,
            ]);

            $this->ledger->record('SUPPLIER_COMPLIANCE_OVERRIDE_GRANTED', $override, ['supplier_id' => $supplier->id, 'scope' => $scope->value, 'expires_at' => $expiresAt->toIso8601String()]);

            return $override;
        });
    }

    /**
     * @throws SupplierQualificationException
     */
    public function revoke(ComplianceOverride $override, string $userId, ?string $reason): ComplianceOverride
    {
        return DB::transaction(function () use ($override, $userId, $reason): ComplianceOverride {
            $locked = ComplianceOverride::query()->whereKey($override->id)->lockForUpdate()->firstOrFail();

            if ($locked->revoked_at !== null) {
                throw SupplierQualificationException::conflict('override_already_revoked');
            }

            $locked->update(['revoked_at' => now(), 'revoked_by' => $userId, 'revoke_reason' => $reason]);
            $this->ledger->record('SUPPLIER_COMPLIANCE_OVERRIDE_REVOKED', $locked, ['supplier_id' => $locked->supplier_id, 'scope' => $locked->scope]);

            return $locked;
        });
    }

    /**
     * The override of the company that covers the operation of the supplier right now, or null.
     */
    public function activeFor(string $tenantId, string $supplierId, ComplianceScope $operation): ?ComplianceOverride
    {
        return InTenant::run($tenantId, fn (): ?ComplianceOverride => ComplianceOverride::query()
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', $supplierId)
            ->active()
            ->orderByDesc('expires_at')
            ->get()
            ->first(static fn (ComplianceOverride $override): bool => $override->coverage()->covers($operation)));
    }

    /**
     * Counts and audits the use of an override that let a blocked operation through.
     *
     * @param  list<array{requirement_id: string, code: string, reason: string}>  $issues
     */
    public function recordUse(ComplianceOverride $override, ComplianceScope $operation, array $issues): void
    {
        $override->forceFill(['use_count' => $override->use_count + 1, 'last_used_at' => now()])->save();
        $this->ledger->record('SUPPLIER_COMPLIANCE_OVERRIDE_USED', $override, [
            'supplier_id' => $override->supplier_id,
            'operation' => $operation->value,
            'documents' => array_map(static fn (array $issue): string => $issue['code'].':'.$issue['reason'], $issues),
        ]);
    }
}
