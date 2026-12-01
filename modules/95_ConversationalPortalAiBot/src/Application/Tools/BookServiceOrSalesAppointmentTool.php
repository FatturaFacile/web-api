<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Tools;

use App\Models\Appointment;
use App\Services\Appointments\AppointmentSchedulingService;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Domain\Enums\CardType;
use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;
use Modules\Procurement\Models\Supplier;
use RuntimeException;

/**
 * Lists the free service / sales appointment slots and books one for the authenticated account. A slot is booked only when the server's own calendar
 * says it is free: the model can propose a time, never create one outside the offered grid.
 */
final class BookServiceOrSalesAppointmentTool implements BotTool
{
    public function __construct(private readonly AppointmentSchedulingService $scheduling) {}

    public function name(): string
    {
        return 'book_service_or_sales_appointment';
    }

    public function description(): string
    {
        return 'Lists the free appointment slots (action list, optional date) or books one (action book, date and time). Optional title.';
    }

    public function parameters(): array
    {
        return [
            'type' => 'object',
            'properties' => [
                'action' => ['type' => 'string', 'enum' => ['list', 'book']],
                'date' => ['type' => 'string', 'description' => 'Day, YYYY-MM-DD'],
                'time' => ['type' => 'string', 'description' => 'Start time, HH:MM'],
                'title' => ['type' => 'string', 'description' => 'Purpose of the appointment'],
            ],
            'required' => ['action'],
        ];
    }

    public function roles(): array
    {
        return [PartyRole::Customer, PartyRole::Supplier];
    }

    public function execute(ActorSecurityContext $actor, array $arguments): ToolResult
    {
        $contactId = $actor->partyRole === PartyRole::Customer
            ? $actor->accountId
            : (string) (Supplier::query()->where('tenant_id', $actor->tenantId)->whereKey($actor->accountId)->value('contact_id') ?? '');

        if ($contactId === null || $contactId === '') {
            return ToolResult::empty('portal_chatbot.reply.appointment_unavailable');
        }

        $date = $this->parseDate($arguments['date'] ?? null);
        $slots = $this->freeSlots($actor->tenantId, $date);

        if (($arguments['action'] ?? 'list') !== 'book') {
            return $this->slotsResult($slots);
        }

        $time = is_string($arguments['time'] ?? null) && preg_match('/^\d{1,2}:\d{2}$/', $arguments['time']) === 1 ? $arguments['time'] : null;

        if ($date === null || $time === null) {
            return $this->slotsResult($slots);
        }

        $start = CarbonImmutable::parse($date->toDateString().' '.$time);
        $match = array_values(array_filter($slots, static fn (CarbonImmutable $slot): bool => $slot->equalTo($start)));

        if ($match === []) {
            return $this->slotsResult($slots, 'portal_chatbot.reply.appointment_taken');
        }

        $status = $this->scheduling->getStatusByCode('scheduled') ?? throw new RuntimeException('The appointment status "scheduled" is not configured.');
        $minutes = (int) config('portal_chatbot.appointments.slot_minutes', 60);
        $title = trim(mb_substr((string) ($arguments['title'] ?? ''), 0, 190)) ?: (string) __('portal_chatbot.appointment.default_title');

        $appointment = DB::transaction(fn (): Appointment => Appointment::query()->create([
            'tenant_id' => $actor->tenantId,
            'appointment_number' => $this->scheduling->generateAppointmentNumber(),
            'status_id' => $status->id,
            'contact_id' => $contactId,
            'title' => $title,
            'description' => $title,
            'customer_notes' => (string) __('portal_chatbot.appointment.booked_by_bot'),
            'starts_at' => $start,
            'ends_at' => $start->addMinutes($minutes),
            'estimated_duration_minutes' => $minutes,
            'is_portal_visible' => true,
        ]));

        $entry = [
            'appointment_id' => (string) $appointment->id,
            'appointment_number' => (string) $appointment->appointment_number,
            'title' => $title,
            'starts_at' => $start->toIso8601String(),
            'ends_at' => $start->addMinutes($minutes)->toIso8601String(),
        ];

        return new ToolResult(
            true,
            $entry,
            [new VerifiedFact(FactKind::Reference, $entry['appointment_number'], 'appointment', 'appointment')],
            [['type' => CardType::AppointmentCard->value, 'payload' => $entry + ['slots' => []]]],
            [],
            ['key' => 'portal_chatbot.reply.appointment_booked', 'params' => ['number' => $entry['appointment_number'], 'when' => $start->format('Y-m-d H:i')]],
        );
    }

    /**
     * @param  list<CarbonImmutable>  $slots
     */
    private function slotsResult(array $slots, string $key = 'portal_chatbot.reply.appointment_slots'): ToolResult
    {
        $max = (int) config('portal_chatbot.appointments.max_slots', 6);
        $offered = array_slice($slots, 0, $max);

        if ($offered === []) {
            return ToolResult::empty('portal_chatbot.reply.appointment_none');
        }

        $labels = array_map(static fn (CarbonImmutable $slot): string => $slot->format('Y-m-d H:i'), $offered);

        return new ToolResult(
            true,
            ['slots' => $labels],
            [],
            [['type' => CardType::AppointmentCard->value, 'payload' => ['slots' => $labels]]],
            [],
            ['key' => $key, 'params' => ['slots' => implode(', ', $labels)]],
        );
    }

    /**
     * Free slots of the booking window (or of the requested day), already filtered against the calendar of the tenant.
     *
     * @return list<CarbonImmutable>
     */
    private function freeSlots(string $tenantId, ?CarbonImmutable $day): array
    {
        $config = (array) config('portal_chatbot.appointments');
        $minutes = (int) ($config['slot_minutes'] ?? 60);
        $from = ($day ?? CarbonImmutable::now())->startOfDay();
        $days = $day === null ? (int) ($config['days_ahead'] ?? 14) : 1;
        $to = $from->addDays($days);

        $busy = Appointment::query()
            ->where('tenant_id', $tenantId)
            ->whereNull('cancelled_at')
            ->where('starts_at', '<', $to)
            ->where('ends_at', '>', $from)
            ->get(['starts_at', 'ends_at']);

        $slots = [];

        for ($cursor = $from; $cursor < $to; $cursor = $cursor->addDay()) {
            if (! in_array($cursor->dayOfWeekIso, (array) ($config['working_days'] ?? [1, 2, 3, 4, 5]), true)) {
                continue;
            }

            $open = CarbonImmutable::parse($cursor->toDateString().' '.($config['day_start'] ?? '09:00'));
            $close = CarbonImmutable::parse($cursor->toDateString().' '.($config['day_end'] ?? '17:00'));

            for ($slot = $open; $slot->addMinutes($minutes) <= $close; $slot = $slot->addMinutes($minutes)) {
                $end = $slot->addMinutes($minutes);

                if ($slot <= CarbonImmutable::now()) {
                    continue;
                }

                $taken = $busy->contains(fn (Appointment $appointment): bool => $appointment->starts_at < $end && $appointment->ends_at > $slot);

                if (! $taken) {
                    $slots[] = $slot;
                }
            }
        }

        return $slots;
    }

    private function parseDate(mixed $value): ?CarbonImmutable
    {
        if (! is_string($value) || preg_match('/^\d{4}-\d{2}-\d{2}$/', $value) !== 1) {
            return null;
        }

        try {
            return CarbonImmutable::parse($value)->startOfDay();
        } catch (\Throwable) {
            return null;
        }
    }
}
