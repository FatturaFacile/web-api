<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Database\Eloquent\Collection;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Models\PoOverride;

/**
 * Audited overrides of the purchase order gate: granted by an authorised compliance or purchasing manager with a written
 * justification, limited to some stages and optionally to a date, and revocable.
 */
final readonly class OverrideService
{
    public const int MinReasonLength = 10;

    public function __construct(private SupplierMasterAudit $audit) {}

    /**
     * @param  list<string>  $actions  create, approve and / or issue
     *
     * @throws ProcurementRuleViolation when the justification is too short
     */
    public function grant(Supplier $supplier, array $actions, string $reason, ?string $validUntil, string $userId): PoOverride
    {
        if (mb_strlen(trim($reason)) < self::MinReasonLength) {
            throw new ProcurementRuleViolation('The override needs a justification of at least '.self::MinReasonLength.' characters.', 'reason');
        }

        $override = PoOverride::query()->create([
            'supplier_id' => $supplier->id,
            'actions' => array_values(array_unique($actions)),
            'reason' => trim($reason),
            'valid_until' => $validUntil,
            'granted_by' => $userId,
        ]);

        $this->audit->record('SUPPLIER_PO_OVERRIDE_GRANTED', $override, null, ['supplier_id' => $supplier->id, 'actions' => $override->actions, 'reason' => $override->reason, 'valid_until' => $validUntil, 'granted_by' => $userId]);

        return $override;
    }

    public function revoke(PoOverride $override, string $userId): PoOverride
    {
        $override->update(['revoked_at' => now(), 'revoked_by' => $userId]);
        $this->audit->record('SUPPLIER_PO_OVERRIDE_REVOKED', $override, null, ['revoked_by' => $userId]);

        return $override->refresh();
    }

    /**
     * @return Collection<int, PoOverride>
     */
    public function forSupplier(Supplier $supplier): Collection
    {
        return PoOverride::query()->where('supplier_id', $supplier->id)->latest('created_at')->get();
    }
}
