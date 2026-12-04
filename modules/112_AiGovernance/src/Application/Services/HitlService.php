<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Domain\Enums\AuditStatus;
use Modules\AiGovernance\Domain\Enums\HitlStatus;
use Modules\AiGovernance\Domain\Exceptions\AiGovernanceRuleException;
use Modules\AiGovernance\Models\AiAuditLog;

/**
 * Human in the loop (EU AI Act art. 14, nLPD art. 21): an AI result that would change accounting, tax or HR data waits in the register as pending until a
 * reviewer approves or rejects it. The decision is taken once and recorded with the reviewer, the time and the notes.
 */
final class HitlService
{
    use RunsInTenant;

    public function approve(string $tenantId, string $auditLogId, string $reviewerId, ?string $notes): AiAuditLog
    {
        return $this->decide($tenantId, $auditLogId, $reviewerId, $notes, true);
    }

    public function reject(string $tenantId, string $auditLogId, string $reviewerId, ?string $notes): AiAuditLog
    {
        if (trim((string) $notes) === '') {
            throw AiGovernanceRuleException::because('hitl_notes_required');
        }

        return $this->decide($tenantId, $auditLogId, $reviewerId, $notes, false);
    }

    /**
     * A downstream module asks before it mutates data on the strength of an AI answer: only a record that needs no review, or that was approved, passes.
     */
    public function isApproved(string $tenantId, string $auditLogId): bool
    {
        return $this->inTenant($tenantId, static function () use ($tenantId, $auditLogId): bool {
            $log = AiAuditLog::query()->where('tenant_id', $tenantId)->find($auditLogId);

            return $log !== null && in_array($log->hitl_status, [HitlStatus::NOT_REQUIRED, HitlStatus::APPROVED], true) && ! $log->status->isBlockedOrFailed();
        });
    }

    private function decide(string $tenantId, string $auditLogId, string $reviewerId, ?string $notes, bool $approve): AiAuditLog
    {
        return $this->inTenant($tenantId, function () use ($tenantId, $auditLogId, $reviewerId, $notes, $approve): AiAuditLog {
            return DB::transaction(function () use ($tenantId, $auditLogId, $reviewerId, $notes, $approve): AiAuditLog {
                $log = AiAuditLog::query()->where('tenant_id', $tenantId)->lockForUpdate()->findOrFail($auditLogId);

                if ($log->hitl_status !== HitlStatus::PENDING) {
                    throw AiGovernanceRuleException::because('hitl_not_pending', 409);
                }

                $log->forceFill([
                    'hitl_status' => $approve ? HitlStatus::APPROVED : HitlStatus::REJECTED,
                    'status' => $approve ? AuditStatus::HITL_APPROVED : AuditStatus::HITL_REJECTED,
                    'hitl_reviewed_by' => $reviewerId,
                    'hitl_reviewed_at' => now(),
                    'hitl_notes' => $notes,
                ])->save();

                return $log->refresh();
            });
        });
    }
}
