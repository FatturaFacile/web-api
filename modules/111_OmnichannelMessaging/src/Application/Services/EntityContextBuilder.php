<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Modules\OmnichannelMessaging\Application\Queries\GetConversationThreadMessagesQuery;
use Modules\OmnichannelMessaging\Application\Queries\ListApprovedTemplatesQuery;
use Modules\OmnichannelMessaging\Application\Support\ResolvedEntity;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;
use Modules\OmnichannelMessaging\Http\Resources\MessageResource;
use Modules\OmnichannelMessaging\Http\Resources\TemplateResource;
use Modules\OmnichannelMessaging\Http\Resources\ThreadResource;
use Modules\OmnichannelMessaging\Models\ConversationThread;

/**
 * Everything the "send via WhatsApp / Telegram / SMS" drawer of an invoice, quote, appointment, order, ticket or customer needs in one call: the
 * conversation so far, the default recipient, whether a PDF and a payment link exist, the templates that can be sent and the values they would take.
 */
final class EntityContextBuilder
{
    public function __construct(
        private readonly LinkedEntityResolver $entities,
        private readonly ListApprovedTemplatesQuery $templates,
        private readonly GetConversationThreadMessagesQuery $messages,
        private readonly TemplateRenderer $renderer,
        private readonly PaymentLinkProvider $paymentLinks,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function build(LinkedEntityType $type, string $id): array
    {
        $entity = $this->entities->resolve($type, $id);
        $thread = $this->threadOf($entity);
        $usable = $this->templates->usable();

        $templates = array_map(function ($template) use ($entity): array {
            return TemplateResource::make($template)->resolve() + ['suggested_variables' => $this->renderer->resolveValues($template, $entity)];
        }, $usable);

        return [
            'thread' => $thread === null ? null : (new ThreadResource($thread->loadMissing(['contact', 'assignedUser', 'latestMessage']), $entity->label))->resolve(),
            'messages' => $thread === null ? [] : MessageResource::collection($this->messages->latest($thread))->resolve(),
            'recipient_phone' => $entity->phone,
            'contact_name' => $entity->contactName(),
            'document_available' => $entity->hasDocument(),
            'payment_link_available' => $this->paymentLinks->available($entity),
            'variables' => $templates === [] ? new \stdClass : ($templates[0]['suggested_variables'] === [] ? new \stdClass : $templates[0]['suggested_variables']),
            'templates' => $templates,
        ];
    }

    /**
     * The thread opened for the record, or else the latest one with the same customer.
     */
    private function threadOf(ResolvedEntity $entity): ?ConversationThread
    {
        $thread = ConversationThread::query()
            ->where('linked_entity_type', $entity->type->value)
            ->where('linked_entity_id', $entity->id())
            ->orderByDesc('last_message_at')
            ->first();

        if ($thread !== null || $entity->contact === null) {
            return $thread;
        }

        return ConversationThread::query()->where('contact_id', $entity->contact->id)->orderByDesc('last_message_at')->first();
    }
}
