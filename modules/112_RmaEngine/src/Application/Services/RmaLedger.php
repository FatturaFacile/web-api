<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Database\Eloquent\Model;

/**
 * Domain events of the RMA engine on the immutable audit ledger. Payloads hold ids, statuses and totals, never free text of people.
 */
final readonly class RmaLedger
{
    public const string ModuleCode = 'MODULE_89_RMA';

    public function __construct(private AuditLedgerInterface $ledger) {}

    /**
     * @param  array<string, mixed>  $details
     */
    public function record(string $action, Model $model, array $details = []): void
    {
        $this->ledger->record($action, $model, null, $details === [] ? null : $details, self::ModuleCode);
    }
}
