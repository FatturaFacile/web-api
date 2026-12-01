<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Carbon;
use Modules\SupplierPortal\Enums\ComplianceScope;

/**
 * An emergency override of the compliance block of a supplier: for the given scope the blocking document issues no
 * longer stop purchase orders and/or payments until it expires or is revoked.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $scope
 * @property string $reason
 * @property string $granted_by
 * @property Carbon $granted_at
 * @property Carbon $expires_at
 * @property Carbon|null $revoked_at
 * @property string|null $revoked_by
 * @property string|null $revoke_reason
 * @property int $use_count
 * @property Carbon|null $last_used_at
 */
final class ComplianceOverride extends BaseEnterpriseModel
{
    protected $table = 'sp_compliance_overrides';

    /**
     * Usage counters are audited as domain events (SUPPLIER_COMPLIANCE_OVERRIDE_USED), not as field changes.
     *
     * @var list<string>
     */
    protected $auditExclude = ['use_count', 'last_used_at'];

    protected function casts(): array
    {
        return [
            'granted_at' => 'datetime',
            'expires_at' => 'datetime',
            'revoked_at' => 'datetime',
            'last_used_at' => 'datetime',
            'use_count' => 'integer',
        ];
    }

    public function coverage(): ComplianceScope
    {
        return ComplianceScope::from((string) $this->scope);
    }

    public function isActive(): bool
    {
        return $this->revoked_at === null && $this->expires_at->isFuture();
    }

    /**
     * Overrides that are neither revoked nor expired.
     *
     * @param  Builder<ComplianceOverride>  $query
     * @return Builder<ComplianceOverride>
     */
    public function scopeActive(Builder $query): Builder
    {
        return $query->whereNull('revoked_at')->where('expires_at', '>', now());
    }
}
