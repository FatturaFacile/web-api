<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use App\Models\Contact;
use Illuminate\Validation\ValidationException;
use Modules\CRM\DTOs\CreateActivityDTO;
use Modules\CRM\Models\Lead;
use Modules\CRM\Services\ActivityService;
use Modules\VoiceAssistants\Application\Services\VoiceEntityFinder;
use Modules\VoiceAssistants\Application\Services\VoiceTextRepository;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Models\VoiceTextTemplate;

/**
 * Dictates a post-visit note on a customer or a lead (Mod 033), with an optional follow-up task for a date. The note is stored as a CRM activity of the
 * regular activity service, so it lands in the timeline of the customer and in the audit trail.
 */
final class CreateCrmVisitNoteIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly VoiceEntityFinder $finder, private readonly ActivityService $activities, private readonly VoiceTextRepository $texts) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::CreateCrmVisitNote;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = ActivityService::class.'::logActivity';
        $query = $context->slotString('customer');
        $note = $context->slotString('note');

        if ($query === null) {
            return $this->ask('crm.ask_customer', $executed, 'customer_missing');
        }

        if ($note === null) {
            return $this->ask('crm.ask_note', $executed, 'note_missing', ['customer' => $query]);
        }

        $contacts = $this->finder->contacts($query);
        $leads = $contacts->isEmpty() ? $this->finder->leads($query) : collect();
        $candidates = $contacts->isNotEmpty() ? $contacts : $leads;

        if ($candidates->isEmpty()) {
            return $this->ask('crm.customer_not_found', $executed, 'customer_not_found', ['query' => $query]);
        }

        if ($candidates->count() > 1) {
            return $this->ask('crm.customer_ambiguous', $executed, 'customer_ambiguous', $this->candidateParams($candidates, fn (object $record): string => $this->label($record)));
        }

        $record = $candidates->first();
        $relatedType = $record instanceof Lead ? 'lead' : 'contact';
        $label = $this->label($record);
        $max = (int) config('voice_assistant.intents.max_note_length', 2000);
        $subject = strtr($this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'crm.note_subject', $context->locale), [':customer' => $label]);
        $actor = (string) $context->user->id;

        try {
            $activity = $this->activities->logActivity(new CreateActivityDTO(
                tenantId: $context->tenantId(),
                companyId: null,
                subject: mb_substr($subject, 0, 255),
                type: 'note',
                relatedType: $relatedType,
                relatedId: (string) $record->getKey(),
                notes: mb_substr($note, 0, $max),
                metadata: ['source' => 'voice_assistant', 'platform' => $context->platform->value],
            ), $actor);
        } catch (ValidationException) {
            return IntentResult::fail('crm.note_rejected', 'note_rejected', $executed, ['customer' => $label]);
        }

        $data = ['activity_id' => (string) $activity->id, 'related_type' => $relatedType, 'related_id' => (string) $record->getKey()];
        $followUp = $this->followUpDate($context->slotString('follow_up_date'));

        if ($followUp !== null) {
            $task = $this->activities->logActivity(new CreateActivityDTO(
                tenantId: $context->tenantId(),
                companyId: null,
                subject: mb_substr(strtr($this->texts->text(VoiceTextTemplate::KIND_PROMPT, 'crm.follow_up_subject', $context->locale), [':customer' => $label]), 0, 255),
                type: 'follow_up',
                dueDate: $followUp,
                relatedType: $relatedType,
                relatedId: (string) $record->getKey(),
                notes: mb_substr($note, 0, $max),
                metadata: ['source' => 'voice_assistant', 'platform' => $context->platform->value],
            ), $actor);
            $data['follow_up_activity_id'] = (string) $task->id;

            return IntentResult::say('crm.note_created_follow_up', $executed, ['customer' => $label, 'date' => $followUp], $data);
        }

        return IntentResult::say('crm.note_created', $executed, ['customer' => $label], $data);
    }

    private function followUpDate(?string $spoken): ?string
    {
        if ($spoken !== null && preg_match('/^\d{4}-\d{2}-\d{2}$/', $spoken) === 1 && $spoken >= now()->toDateString()) {
            return $spoken;
        }

        return null;
    }

    private function label(object $record): string
    {
        if ($record instanceof Contact || $record instanceof Lead) {
            $company = trim((string) $record->company_name);
            $person = trim(((string) $record->first_name).' '.((string) $record->last_name));

            return $company !== '' ? $company : ($person !== '' ? $person : '-');
        }

        return '-';
    }
}
