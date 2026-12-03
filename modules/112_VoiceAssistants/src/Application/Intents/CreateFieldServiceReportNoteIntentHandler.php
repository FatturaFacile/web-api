<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\ServiceManagement\Enums\MessageAuthorType;
use Modules\ServiceManagement\Enums\MessageVisibility;
use Modules\ServiceManagement\Models\Ticket;
use Modules\ServiceManagement\Services\Helpdesk\TicketMessageWriter;
use Modules\VoiceAssistants\Application\Services\VoiceEntityFinder;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Dictates the technical notes of an intervention on an open service ticket (Mod 084). The note is an internal message of the ticket, written by the
 * regular helpdesk writer in the name of the speaker.
 */
final class CreateFieldServiceReportNoteIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly VoiceEntityFinder $finder, private readonly TicketMessageWriter $messages) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::CreateFieldServiceReportNote;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = TicketMessageWriter::class.'::write';
        $query = $context->slotString('ticket');
        $note = $context->slotString('note');

        if ($query === null) {
            return $this->ask('fsr.ask_ticket', $executed, 'ticket_missing');
        }

        if ($note === null) {
            return $this->ask('fsr.ask_note', $executed, 'note_missing', ['ticket' => $query]);
        }

        $tickets = $this->finder->activeTickets($query);

        if ($tickets->isEmpty()) {
            return $this->ask('fsr.no_open_ticket', $executed, 'ticket_not_found', ['query' => $query]);
        }

        if ($tickets->count() > 1) {
            return $this->ask('fsr.ticket_ambiguous', $executed, 'ticket_ambiguous', $this->candidateParams($tickets, static fn (object $ticket): string => (string) $ticket->ticket_number));
        }

        /** @var Ticket $ticket */
        $ticket = $tickets->first();
        $message = $this->messages->write($ticket, [
            'author_type' => MessageAuthorType::Staff->value,
            'author_user_id' => (string) $context->user->id,
            'author_name' => (string) $context->user->name,
            'visibility' => MessageVisibility::Internal->value,
            'channel' => 'voice',
            'body' => mb_substr($note, 0, (int) config('voice_assistant.intents.max_note_length', 2000)),
        ]);

        return IntentResult::say('fsr.note_added', $executed, ['ticket' => (string) $ticket->ticket_number], [
            'ticket_id' => (string) $ticket->id,
            'ticket_number' => (string) $ticket->ticket_number,
            'message_id' => (string) $message->id,
        ]);
    }
}
