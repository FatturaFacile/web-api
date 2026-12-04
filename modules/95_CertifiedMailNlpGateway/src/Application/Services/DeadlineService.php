<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use DateTimeImmutable;
use DateTimeZone;
use Illuminate\Support\Carbon;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Domain\Services\DeadlineCalculator;
use Modules\CertifiedMailNlpGateway\Domain\Services\UrgencyClassifier;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\DeadlineClause;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;
use Modules\CRM\Models\Activity;

/**
 * Peremptory deadlines of the acts: computes them from the legal date of delivery (the receipt, not the date the message was read), keeps their traffic
 * light current, opens the high-priority ERP task of each and keeps the denormalized urgency of the message.
 */
final class DeadlineService
{
    public function __construct(private readonly DeadlineCalculator $calculator, private readonly UrgencyClassifier $urgency) {}

    /**
     * @param  list<DeadlineClause>  $clauses
     * @return list<ExtractedLegalDeadline>
     */
    public function createFromClauses(CertifiedMessage $message, array $clauses, DateTimeImmutable $deliveredAt): array
    {
        $created = [];

        foreach ($clauses as $clause) {
            $created[] = $this->create($message, $clause, $deliveredAt);
        }

        $this->refreshMessage($message);

        return $created;
    }

    public function resolve(string $deadlineId, ?string $userId, ?string $note): ExtractedLegalDeadline
    {
        $deadline = ExtractedLegalDeadline::query()->find($deadlineId) ?? throw CertifiedMailException::notFound('deadline_not_found');

        if (! $deadline->isOpen()) {
            return $deadline;
        }

        $deadline->forceFill([
            'status' => ExtractedLegalDeadline::RESOLVED, 'resolved_by' => $userId, 'resolved_at' => now(), 'resolution_note' => $note,
            'acknowledged_by' => $deadline->acknowledged_by ?? $userId, 'acknowledged_at' => $deadline->acknowledged_at ?? now(),
        ])->save();

        if ($deadline->task_id !== null) {
            Activity::query()->whereKey($deadline->task_id)->update(['status' => 'completed', 'completed_at' => now()]);
        }

        $message = CertifiedMessage::query()->find($deadline->certified_message_id);

        if ($message !== null) {
            $this->refreshMessage($message);
        }

        return $deadline->refresh();
    }

    /**
     * Recomputes the traffic light of the open deadlines of the active company and the denormalized urgency of their messages (the days pass, the colour changes).
     */
    public function refreshAll(): int
    {
        $messageIds = [];

        foreach (ExtractedLegalDeadline::query()->where('status', ExtractedLegalDeadline::OPEN)->get() as $deadline) {
            $level = $this->level($deadline);

            if ($level !== $deadline->urgency_level) {
                $deadline->forceFill(['urgency_level' => $level])->save();
                $messageIds[$deadline->certified_message_id] = true;
            }
        }

        foreach (array_keys($messageIds) as $id) {
            $message = CertifiedMessage::query()->find($id);

            if ($message !== null) {
                $this->refreshMessage($message);
            }
        }

        return count($messageIds);
    }

    /**
     * The message shows its most urgent open deadline: the worst traffic light, then the nearest date.
     */
    public function refreshMessage(CertifiedMessage $message): void
    {
        $open = ExtractedLegalDeadline::query()->where('certified_message_id', $message->getKey())->where('status', ExtractedLegalDeadline::OPEN)->get();

        if ($open->isEmpty()) {
            $message->forceFill(['urgency_level' => null, 'next_due_at' => null])->save();

            return;
        }

        $worst = $open->sortBy(static fn (ExtractedLegalDeadline $deadline): array => [$deadline->urgency_level->rank(), $deadline->due_at->getTimestamp()])->first();

        $message->forceFill(['urgency_level' => $worst?->urgency_level, 'next_due_at' => $open->min('due_at')])->save();
    }

    public function level(ExtractedLegalDeadline $deadline): UrgencyLevel
    {
        return $this->urgency->classify(now()->toDateTimeImmutable(), $deadline->due_at->toDateTimeImmutable(), $deadline->is_immediate, ! $deadline->isOpen());
    }

    public function daysRemaining(ExtractedLegalDeadline $deadline): int
    {
        return $this->urgency->daysRemaining(now()->toDateTimeImmutable(), $deadline->due_at->toDateTimeImmutable());
    }

    private function create(CertifiedMessage $message, DeadlineClause $clause, DateTimeImmutable $deliveredAt): ExtractedLegalDeadline
    {
        $zone = new DateTimeZone($clause->jurisdiction === Jurisdiction::Switzerland ? 'Europe/Zurich' : 'Europe/Rome');
        $notifiedOn = $deliveredAt->setTimezone($zone);
        $computation = $clause->immediate || $clause->value === null
            ? $this->calculator->immediate($notifiedOn)
            : $this->calculator->compute($notifiedOn, $clause->value, $clause->unit, $clause->jurisdiction);
        $dueAt = Carbon::instance($computation->dueDate)->endOfDay();

        $deadline = new ExtractedLegalDeadline([
            'tenant_id' => $message->tenant_id,
            'certified_message_id' => $message->getKey(),
            'clause_excerpt' => $clause->excerpt,
            'rule_code' => $clause->ruleCode,
            'offset_value' => $clause->value,
            'offset_unit' => $clause->unit,
            'start_date' => $computation->startDate->format('Y-m-d'),
            'calendar_jurisdiction' => $clause->jurisdiction->value,
            'raw_due_date' => $computation->rawDueDate->format('Y-m-d'),
            'due_at' => $dueAt,
            'calendar_adjusted' => $computation->calendarAdjusted,
            'is_immediate' => $clause->immediate,
            'status' => ExtractedLegalDeadline::OPEN,
        ]);
        $deadline->urgency_level = $this->level($deadline);
        $deadline->save();

        $deadline->forceFill(['task_id' => $this->openTask($message, $deadline)])->save();

        return $deadline;
    }

    /**
     * High-priority ERP task (CRM activity) that carries the deadline to the person in charge, due on the day the term ends.
     */
    private function openTask(CertifiedMessage $message, ExtractedLegalDeadline $deadline): string
    {
        $activity = new Activity([
            'tenant_id' => $message->tenant_id,
            'subject' => mb_substr(__('certified_mail.task.subject', ['subject' => (string) ($message->subject ?? $message->message_id)]), 0, 200),
            'type' => 'task',
            'status' => 'pending',
            'priority' => $deadline->urgency_level === UrgencyLevel::CriticalRed || $deadline->urgency_level === UrgencyLevel::ExpiredBlack ? 'urgent' : 'high',
            'due_date' => $deadline->due_at,
            'reminder_at' => $deadline->due_at->copy()->subDays(3)->startOfDay(),
            'assigned_user_id' => $message->assigned_user_id,
            'related_type' => 'certified_message',
            'related_id' => $message->getKey(),
            'notes' => $deadline->clause_excerpt,
            'metadata' => ['source' => 'certified_mail', 'deadline_id' => $deadline->getKey(), 'rule_code' => $deadline->rule_code],
        ]);
        $activity->save();

        return (string) $activity->getKey();
    }
}
