<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Database\Eloquent\Model;

/**
 * Writes the supplier master actions (profile changes, overrides, decisions) to the enterprise audit ledger.
 */
final readonly class SupplierMasterAudit
{
    public function __construct(private ?AuditLedgerInterface $ledger = null) {}

    /**
     * @param  array<string, mixed>|null  $before
     * @param  array<string, mixed>|null  $after
     */
    public function record(string $action, Model $model, ?array $before = null, ?array $after = null): void
    {
        $this->ledger?->record(
            action: strtoupper($action),
            model: $model,
            payloadBefore: $before,
            payloadAfter: $after,
            moduleCode: 'PROCUREMENT',
        );
    }
}
