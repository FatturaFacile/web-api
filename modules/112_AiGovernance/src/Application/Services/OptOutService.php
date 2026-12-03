<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Domain\Enums\OptOutSubjectType;
use Modules\AiGovernance\Domain\Exceptions\AiGovernanceRuleException;
use Modules\AiGovernance\Domain\Exceptions\AiOptOutException;
use Modules\AiGovernance\Models\AiOptOut;

/**
 * The right to object (nLPD, GDPR) to the AI processing: immediate and effective for the next request. It covers users of the company and the persons
 * of the registry (customers, suppliers, employees); employees are identified by their user id.
 */
final class OptOutService
{
    use RunsInTenant;

    public function isOptedOut(string $tenantId, OptOutSubjectType $type, string $subjectId): bool
    {
        return $this->status($tenantId, $type, $subjectId) !== null;
    }

    /**
     * The active opt-out of a subject, if any.
     */
    public function status(string $tenantId, OptOutSubjectType $type, string $subjectId): ?AiOptOut
    {
        return AiOptOut::query()->where('tenant_id', $tenantId)->where('subject_type', $type->value)->where('subject_id', $subjectId)->active()->first();
    }

    /**
     * Stops the request when the user or any subject it is about objected to the AI processing.
     *
     * @param  list<array{type: string, id: string}>  $subjects
     *
     * @throws AiOptOutException
     */
    public function assertAllowed(string $tenantId, ?string $userId, array $subjects = []): void
    {
        $checks = $userId !== null ? [['type' => OptOutSubjectType::USER->value, 'id' => $userId]] : [];

        foreach ([...$checks, ...$subjects] as $subject) {
            $type = OptOutSubjectType::tryFrom($subject['type']);

            if ($type !== null && $this->isOptedOut($tenantId, $type, $subject['id'])) {
                throw new AiOptOutException($type->value, $subject['id']);
            }
        }
    }

    /**
     * Idempotent: an active opt-out of the subject is returned as it is.
     */
    public function optOut(string $tenantId, OptOutSubjectType $type, string $subjectId, ?string $reason, ?string $byUserId): AiOptOut
    {
        return $this->inTenant($tenantId, function () use ($tenantId, $type, $subjectId, $reason, $byUserId): AiOptOut {
            $this->assertSubjectExists($tenantId, $type, $subjectId);

            return $this->status($tenantId, $type, $subjectId) ?? AiOptOut::query()->create([
                'tenant_id' => $tenantId,
                'subject_type' => $type,
                'subject_id' => $subjectId,
                'reason' => $reason,
                'opted_out_by' => $byUserId,
                'opted_out_at' => now(),
            ]);
        });
    }

    /**
     * Revokes an opt-out: the row stays as the evidence of the objection and of its withdrawal.
     */
    public function revoke(string $tenantId, string $id, ?string $byUserId): AiOptOut
    {
        return $this->inTenant($tenantId, function () use ($tenantId, $id, $byUserId): AiOptOut {
            $optOut = AiOptOut::query()->where('tenant_id', $tenantId)->findOrFail($id);

            if ($optOut->revoked_at === null) {
                $optOut->forceFill(['revoked_at' => now(), 'revoked_by' => $byUserId])->save();
            }

            return $optOut->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $filters  subject_type, subject_id, active
     * @return LengthAwarePaginator<int, AiOptOut>
     */
    public function paginate(string $tenantId, array $filters, int $perPage): LengthAwarePaginator
    {
        return AiOptOut::query()
            ->where('tenant_id', $tenantId)
            ->when(isset($filters['subject_type']), static fn (Builder $q) => $q->where('subject_type', $filters['subject_type']))
            ->when(isset($filters['subject_id']), static fn (Builder $q) => $q->where('subject_id', $filters['subject_id']))
            ->when(isset($filters['active']), static fn (Builder $q) => filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN) ? $q->whereNull('revoked_at') : $q->whereNotNull('revoked_at'))
            ->orderByDesc('opted_out_at')
            ->paginate($perPage);
    }

    private function assertSubjectExists(string $tenantId, OptOutSubjectType $type, string $subjectId): void
    {
        $exists = match ($type) {
            OptOutSubjectType::CUSTOMER => DB::table('contacts')->where('tenant_id', $tenantId)->where('id', $subjectId)->whereNull('deleted_at')->exists(),
            OptOutSubjectType::SUPPLIER => DB::table('suppliers')->where('tenant_id', $tenantId)->where('id', $subjectId)->whereNull('deleted_at')->exists(),
            OptOutSubjectType::USER, OptOutSubjectType::EMPLOYEE => DB::table('tenant_user')->where('tenant_id', $tenantId)->where('user_id', $subjectId)->exists(),
        };

        if (! $exists) {
            throw AiGovernanceRuleException::because('subject_not_found', 422, ['subject' => $type->value]);
        }
    }
}
