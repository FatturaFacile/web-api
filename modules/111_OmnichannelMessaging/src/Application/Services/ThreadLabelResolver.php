<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Models\Appointment;
use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Quote;
use App\Models\SalesOrder;
use App\Models\Ticket;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;
use Modules\OmnichannelMessaging\Models\ConversationThread;

/**
 * Short labels (invoice number, appointment title ...) of the records the threads of a page are linked to, fetched with one query per record type.
 */
final class ThreadLabelResolver
{
    /**
     * @param  iterable<ConversationThread>  $threads
     * @return array<string, string> thread id => label
     */
    public function labels(iterable $threads): array
    {
        $ids = [];

        foreach ($threads as $thread) {
            if ($thread->linked_entity_type !== null && $thread->linked_entity_id !== null) {
                $ids[$thread->linked_entity_type->value][$thread->linked_entity_id] = true;
            }
        }

        $names = [];

        foreach ($ids as $type => $set) {
            $names[$type] = $this->fetch(LinkedEntityType::from($type), array_keys($set));
        }

        $labels = [];

        foreach ($threads as $thread) {
            if ($thread->linked_entity_type !== null && $thread->linked_entity_id !== null) {
                $label = $names[$thread->linked_entity_type->value][$thread->linked_entity_id] ?? null;

                if ($label !== null && $label !== '') {
                    $labels[$thread->id] = $label;
                }
            }
        }

        return $labels;
    }

    /**
     * @param  list<string>  $ids
     * @return array<string, string>
     */
    private function fetch(LinkedEntityType $type, array $ids): array
    {
        return match ($type) {
            LinkedEntityType::Invoice => Invoice::query()->whereKey($ids)->pluck('invoice_number', 'id')->map(strval(...))->all(),
            LinkedEntityType::Quote => Quote::query()->whereKey($ids)->pluck('quote_number', 'id')->map(strval(...))->all(),
            LinkedEntityType::SalesOrder => SalesOrder::query()->whereKey($ids)->pluck('order_number', 'id')->map(strval(...))->all(),
            LinkedEntityType::Appointment => Appointment::query()->whereKey($ids)->get(['id', 'appointment_number', 'title'])->mapWithKeys(static fn (Appointment $appointment): array => [(string) $appointment->id => (string) ($appointment->appointment_number ?: $appointment->title)])->all(),
            LinkedEntityType::SupportTicket => Ticket::query()->whereKey($ids)->pluck('subject', 'id')->map(strval(...))->all(),
            LinkedEntityType::Contact => Contact::query()->whereKey($ids)->get(['id', 'company_name', 'first_name', 'last_name'])->mapWithKeys(static fn (Contact $contact): array => [(string) $contact->id => trim((string) ($contact->company_name ?: $contact->first_name.' '.$contact->last_name))])->all(),
        };
    }
}
