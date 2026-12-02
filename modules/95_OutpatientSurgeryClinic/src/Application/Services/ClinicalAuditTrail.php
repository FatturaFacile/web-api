<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Services;

use Enterprise\AuditLedger\Services\AuditLedgerService;
use Illuminate\Database\Eloquent\Model;

/**
 * Append-only audit of the clinical records on the probative ledger (hash chain, never updated): every read of a surgical record, WHO checklist,
 * narcotic register or fee split, and every state transition. The create / update / delete of the models is recorded by the models themselves; this
 * trail adds what a model cannot see: the reads and the named transitions. Patient identity and clinical text never enter the payload.
 */
final class ClinicalAuditTrail
{
    public const string MODULE = 'outpatient_surgery_clinic';

    public function __construct(private readonly AuditLedgerService $ledger) {}

    /**
     * @param  array<string, mixed>  $context  ids and counts only
     */
    public function viewed(Model $model, array $context = []): void
    {
        $this->ledger->record('VIEWED', $model, null, ['context' => $context], self::MODULE);
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public function transition(Model $model, string $from, string $to, array $context = []): void
    {
        $this->ledger->record('STATE_TRANSITION', $model, ['status' => $from], ['status' => $to] + $context, self::MODULE);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    public function event(string $action, Model $model, array $payload = []): void
    {
        $this->ledger->record($action, $model, null, $payload, self::MODULE);
    }
}
