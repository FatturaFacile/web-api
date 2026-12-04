<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\CertifiedMailNlpGateway\Application\Services\EntityDirectory;
use Modules\CertifiedMailNlpGateway\Application\Services\MessageQueries;
use Modules\CertifiedMailNlpGateway\Application\Services\PreservationService;
use Modules\CertifiedMailNlpGateway\Application\Services\ReplyService;
use Modules\CertifiedMailNlpGateway\Application\Services\WorkflowService;
use Modules\CertifiedMailNlpGateway\Domain\Enums\LinkedEntityType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Http\Controllers\Concerns\InteractsWithCertifiedMail;
use Modules\CertifiedMailNlpGateway\Http\Requests\AssignMessageRequest;
use Modules\CertifiedMailNlpGateway\Http\Requests\LinkEntityRequest;
use Modules\CertifiedMailNlpGateway\Http\Requests\ReplyRequest;
use Modules\CertifiedMailNlpGateway\Http\Requests\TriageRequest;
use Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource;
use Modules\CertifiedMailNlpGateway\Http\Resources\MessageResource;
use Modules\CertifiedMailNlpGateway\Infrastructure\Storage\EnvelopeStore;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use OpenApi\Attributes as OA;

/**
 * The certified inbox: messages, the envelope proof, triage, linking, replies and the hand-over to the digital preservation.
 */
final class MessageController extends Controller
{
    use ApiResponse;
    use InteractsWithCertifiedMail;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/certified-mail/messages', operationId: 'certifiedMailMessagesIndex', summary: 'Certified messages (filter by account_id, direction, provider_type, act_category, urgency_level, triage_status, linked_entity_type/id, date_from, date_to, q)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Messages')])]
    public function index(MessageQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', CertifiedMessage::class);

        return $this->paged($queries->paginate($this->filters(), $this->perPage()), MessageResource::class);
    }

    #[OA\Get(path: '/api/v1/certified-mail/messages/{id}', operationId: 'certifiedMailMessagesShow', summary: 'A certified message with envelope proof, receipts, deadlines and attachments', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Message')])]
    public function show(string $id, MessageQueries $queries): JsonResponse
    {
        $message = $queries->find($id);
        Gate::authorize('view', $message);

        return $this->successResponse(new MessageDetailResource($message), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/messages/{id}/assign', operationId: 'certifiedMailMessagesAssign', summary: 'Assign a message to a person or a role', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Message')])]
    public function assign(AssignMessageRequest $request, string $id, WorkflowService $workflow, MessageQueries $queries): JsonResponse
    {
        Gate::authorize('update', $workflow->find($id));
        $workflow->assign($id, $request->validated('user_id'), $request->validated('role'));

        return $this->successResponse(new MessageDetailResource($queries->find($id)), $this->message('assigned'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/messages/{id}/acknowledge', operationId: 'certifiedMailMessagesAcknowledge', summary: 'Take charge of a message: stops the 24 hour escalation', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Message')])]
    public function acknowledge(string $id, WorkflowService $workflow, MessageQueries $queries): JsonResponse
    {
        Gate::authorize('update', $workflow->find($id));
        $workflow->acknowledge($id, (string) $this->userId());

        return $this->successResponse(new MessageDetailResource($queries->find($id)), $this->message('acknowledged'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/messages/{id}/link-entity', operationId: 'certifiedMailMessagesLink', summary: 'Link a message to a customer, supplier, employee, legal case or project (null entity unlinks)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Message')])]
    public function linkEntity(LinkEntityRequest $request, string $id, WorkflowService $workflow, MessageQueries $queries): JsonResponse
    {
        Gate::authorize('update', $workflow->find($id));
        $workflow->linkEntity($id, LinkedEntityType::from((string) $request->validated('entity_type')), $request->validated('entity_id'));

        return $this->successResponse(new MessageDetailResource($queries->find($id)), $this->message('linked'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/messages/{id}/triage', operationId: 'certifiedMailMessagesTriage', summary: 'Set the triage status of a message (archive, false positive, reopen)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Message')])]
    public function triage(TriageRequest $request, string $id, WorkflowService $workflow, MessageQueries $queries): JsonResponse
    {
        Gate::authorize('update', $workflow->find($id));
        $workflow->setTriage($id, TriageStatus::from((string) $request->validated('triage_status')));

        return $this->successResponse(new MessageDetailResource($queries->find($id)), $this->message('triaged'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/messages/{id}/reply', operationId: 'certifiedMailMessagesReply', summary: 'Send a certified reply through the account of the act (PEC, IncaMail, PrivaSphere)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 201, description: 'Sent message')])]
    public function reply(ReplyRequest $request, string $id, ReplyService $replies, MessageQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $sent = $replies->reply(
            $id, $this->userId(), (string) $request->validated('subject'), (string) $request->validated('body'),
            array_values((array) $request->validated('to_addresses', [])), array_values($request->file('attachments', [])),
        );

        return $this->createdResponse(new MessageDetailResource($queries->find((string) $sent->getKey())), $this->message('reply_sent'));
    }

    #[OA\Post(path: '/api/v1/certified-mail/messages/{id}/preserve', operationId: 'certifiedMailMessagesPreserve', summary: 'Send the cryptographic envelope to the digital preservation (Mod 025)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Message')])]
    public function preserve(string $id, PreservationService $preservation, MessageQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $preservation->preserve($id);

        return $this->successResponse(new MessageDetailResource($queries->find($id)), $this->message('preserved'));
    }

    #[OA\Get(path: '/api/v1/certified-mail/messages/{id}/download/{kind}', operationId: 'certifiedMailMessagesDownload', summary: 'Download the original envelope file: eml, postacert, daticert or signature (.p7s)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function download(string $id, string $kind, MessageQueries $queries, EnvelopeStore $store): Response
    {
        $message = $queries->find($id);
        Gate::authorize('view', $message);

        [$path, $name, $mime] = match ($kind) {
            'eml' => [$message->eml_path, 'message.eml', 'message/rfc822'],
            'postacert' => [$message->postacert_path, 'postacert.eml', 'message/rfc822'],
            'daticert' => [$message->daticert_path, 'daticert.xml', 'application/xml'],
            'signature' => [$message->signature_path, 'smime.p7s', 'application/pkcs7-signature'],
            default => throw CertifiedMailException::notFound('file_not_found'),
        };

        return $this->file($store, $path, $name, $mime);
    }

    #[OA\Get(path: '/api/v1/certified-mail/messages/{id}/attachments/{attachmentId}/download', operationId: 'certifiedMailAttachmentsDownload', summary: 'Download an attachment of a message', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function downloadAttachment(string $id, string $attachmentId, MessageQueries $queries, EnvelopeStore $store): Response
    {
        $message = $queries->find($id);
        Gate::authorize('view', $message);
        $attachment = $message->attachments->firstWhere('id', $attachmentId) ?? throw CertifiedMailException::notFound('file_not_found');

        return $this->file($store, $attachment->storage_path, $attachment->file_name, $attachment->mime_type ?: 'application/octet-stream');
    }

    #[OA\Get(path: '/api/v1/certified-mail/entity-lookup', operationId: 'certifiedMailEntityLookup', summary: 'Search the ERP records a message can be linked to (type, q)', security: self::SECURITY, tags: ['Certified mail'], responses: [new OA\Response(response: 200, description: 'Records')])]
    public function entityLookup(EntityDirectory $entities): JsonResponse
    {
        Gate::authorize('viewAny', CertifiedMessage::class);
        $type = LinkedEntityType::tryFrom((string) request()->query('type')) ?? throw CertifiedMailException::invalid('entity_type_invalid');

        return $this->successResponse($entities->search($type, (string) request()->query('q', '')), $this->message('listed'));
    }

    private function file(EnvelopeStore $store, ?string $path, string $name, string $mime): Response
    {
        $content = $path === null ? null : $store->get($path);

        if ($content === null) {
            throw CertifiedMailException::notFound('file_not_found');
        }

        return response($content, 200, [
            'Content-Type' => $mime,
            'Content-Disposition' => 'attachment; filename="'.addslashes(basename($name)).'"',
            'X-Content-Type-Options' => 'nosniff',
        ]);
    }
}
