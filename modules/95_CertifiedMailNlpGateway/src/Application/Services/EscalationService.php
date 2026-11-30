<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Direction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;
use Modules\CertifiedMailNlpGateway\Events\CertifiedMessageEscalated;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;
use Modules\CertifiedMailNlpGateway\Notifications\CertifiedMessageEscalatedNotification;

/**
 * Anti-forfeiture escalation: an act nobody took charge of is reported to the legal / administrative managers after 24 hours, again after each further 24
 * hours (up to level 3), and at once when a deadline is critical (five days or fewer, or an immediate effect such as a garnishment) or already expired.
 * Taking charge of the message (acknowledge) stops the escalation.
 */
final class EscalationService
{
    public const int MAX_LEVEL = 3;

    public function __construct(private readonly DeadlineService $deadlines, private readonly TenantContext $tenantContext) {}

    /**
     * @return int number of messages escalated
     */
    public function run(): int
    {
        $this->deadlines->refreshAll();

        $after = max(1, (int) config('certified_mail.escalation_after_hours', 24));
        $escalated = 0;
        $recipients = null;

        $candidates = CertifiedMessage::query()
            ->where('direction', Direction::Inbound->value)
            ->whereNull('acknowledged_at')
            ->whereIn('triage_status', [TriageStatus::Unassigned->value, TriageStatus::Assigned->value, TriageStatus::InProgress->value])
            ->where('escalation_level', '<', self::MAX_LEVEL)
            ->where(static function ($query): void {
                $query->where('act_category', '!=', ActCategory::OrdinaryCertifiedComm->value)->orWhereNotNull('next_due_at');
            })
            ->get();

        foreach ($candidates as $message) {
            $level = $this->targetLevel($message, $after);

            if ($level <= $message->escalation_level) {
                continue;
            }

            $recipients ??= $this->managers();
            $this->escalate($message, $level, $recipients);
            $escalated++;
        }

        return $escalated;
    }

    /**
     * @return list<User>
     */
    public function managers(): array
    {
        $tenantId = $this->tenantContext->getTenantId();

        if ($tenantId === null) {
            return [];
        }

        $roles = (array) config('certified_mail.escalation_roles', ['owner', 'admin']);
        $ids = [];

        foreach (DB::table('tenant_user')->where('tenant_id', $tenantId)->whereNull('suspended_at')->get() as $membership) {
            $permissions = $this->permissions($membership->permissions ?? null);

            if (in_array($membership->role, $roles, true) || array_intersect(['*', 'certified_mail.*', 'certified_mail.manage'], $permissions) !== []) {
                $ids[] = (string) $membership->user_id;
            }
        }

        return $ids === [] ? [] : array_values(User::query()->whereIn('id', $ids)->get()->all());
    }

    private function targetLevel(CertifiedMessage $message, int $afterHours): int
    {
        $hours = (int) floor(($message->received_at ?? $message->created_at)->diffInHours(now(), true) / $afterHours);
        $level = min(self::MAX_LEVEL, $hours);

        // A critical or expired deadline is escalated at once.
        if (in_array($message->urgency_level, [UrgencyLevel::CriticalRed, UrgencyLevel::ExpiredBlack], true)) {
            $level = max($level, 1);
        }

        return $level;
    }

    /**
     * @param  list<User>  $recipients
     */
    private function escalate(CertifiedMessage $message, int $level, array $recipients): void
    {
        $ids = array_map(static fn (User $user): string => (string) $user->getKey(), $recipients);
        $message->forceFill(['escalation_level' => $level, 'escalated_at' => now(), 'escalated_to_user_ids' => $ids])->save();

        ExtractedLegalDeadline::query()->where('certified_message_id', $message->getKey())->where('status', ExtractedLegalDeadline::OPEN)
            ->update(['escalation_level' => $level, 'escalated_at' => now(), 'escalated_to_user_ids' => json_encode($ids)]);

        if ($recipients !== []) {
            Notification::send($recipients, new CertifiedMessageEscalatedNotification($message, $level));
        }

        CertifiedMessageEscalated::dispatch($message, $level, $ids);
    }

    /**
     * @return list<string>
     */
    private function permissions(mixed $permissions): array
    {
        while (is_string($permissions)) {
            $permissions = json_decode($permissions, true);
        }

        return is_array($permissions) ? array_values(array_map('strval', $permissions)) : [];
    }
}
