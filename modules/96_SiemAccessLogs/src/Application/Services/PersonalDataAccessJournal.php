<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use Modules\Observability\Tracing\TraceContext;
use Modules\Observability\Tracing\Tracer;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;

/**
 * Journal of the operations on sensitive personal data (CH nLPD / OFDo art. 4: Protokollierung / journalisation): who read, changed, deleted or exported
 * which entity, from which address, under which trace, in the hash chain of the tenant.
 */
final class PersonalDataAccessJournal
{
    public function __construct(private readonly ImmutableLedger $ledger) {}

    public function record(?string $tenantId, ?string $actorUserId, string $entityType, ?string $entityId, DataAccessAction $action, ?string $ipAddress, ?string $traceparent = null): PersonalDataAccessAuditLog
    {
        return $this->ledger->append(PersonalDataAccessAuditLog::class, $tenantId, [
            'actor_user_id' => $actorUserId,
            'subject_entity_type' => mb_substr($entityType, 0, 120),
            'subject_entity_id' => $entityId === null ? null : mb_substr($entityId, 0, 64),
            'action' => $action->value,
            'trace_id' => (TraceContext::fromHeaders($traceparent) ?? app(Tracer::class)->currentContext())?->traceId,
            'ip_address' => $ipAddress,
        ]);
    }
}
