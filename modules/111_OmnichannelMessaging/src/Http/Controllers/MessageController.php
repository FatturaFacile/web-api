<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\OmnichannelMessaging\Application\Commands\DispatchOmnichannelTemplateMessageCommand;
use Modules\OmnichannelMessaging\Application\Handlers\DispatchOmnichannelTemplateMessageHandler;
use Modules\OmnichannelMessaging\Application\Services\EntityContextBuilder;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;
use Modules\OmnichannelMessaging\Http\Controllers\Concerns\RespondsWithPages;
use Modules\OmnichannelMessaging\Http\Requests\DispatchMessageRequest;
use Modules\OmnichannelMessaging\Http\Resources\MessageResource;
use OpenApi\Attributes as OA;

/**
 * Sending a template message from an ERP record, and the context the send drawer of a record needs.
 */
final class MessageController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/omnichannel/messages/dispatch', operationId: 'omnichannelMessageDispatch', summary: 'Send an approved template to the customer of an invoice, quote, appointment, sales order, ticket or contact, optionally with the PDF and a payment link', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 201, description: 'Message queued'), new OA\Response(response: 422, description: 'Refused by the telecom and privacy rules, or invalid data')])]
    public function send(DispatchMessageRequest $request, DispatchOmnichannelTemplateMessageHandler $handler): JsonResponse
    {
        $data = $request->validated();

        $log = $handler->handle(new DispatchOmnichannelTemplateMessageCommand(
            (string) $data['template_id'],
            LinkedEntityType::from((string) $data['entity_type']),
            (string) $data['entity_id'],
            isset($data['recipient_phone']) ? (string) $data['recipient_phone'] : null,
            isset($data['account_id']) ? (string) $data['account_id'] : null,
            (array) ($data['variables'] ?? []),
            (bool) ($data['attach_pdf'] ?? false),
            (bool) ($data['include_payment_link'] ?? false),
            (string) $request->user()?->id,
        ));

        return $this->createdResponse(MessageResource::make($log), __('omnichannel_messages.message_queued'));
    }

    #[OA\Get(path: '/api/v1/omnichannel/entities/{entityType}/{entityId}/context', operationId: 'omnichannelEntityContext', summary: 'Conversation, default recipient, document and payment link availability and sendable templates of an ERP record', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'entityType', in: 'path', required: true, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'entityId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The send context'), new OA\Response(response: 404, description: 'Unknown record')])]
    public function context(string $entityType, string $entityId, EntityContextBuilder $builder): JsonResponse
    {
        $type = LinkedEntityType::tryFrom($entityType);

        abort_if($type === null, 404);

        return $this->successResponse($builder->build($type, $entityId));
    }
}
