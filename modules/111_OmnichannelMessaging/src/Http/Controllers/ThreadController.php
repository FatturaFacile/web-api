<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\OmnichannelMessaging\Application\Commands\SendOmnichannelFreeformReplyCommand;
use Modules\OmnichannelMessaging\Application\Handlers\SendOmnichannelFreeformReplyHandler;
use Modules\OmnichannelMessaging\Application\Queries\GetConversationThreadMessagesQuery;
use Modules\OmnichannelMessaging\Application\Queries\ListConversationThreadsQuery;
use Modules\OmnichannelMessaging\Application\Queries\ListOmnichannelOperatorsQuery;
use Modules\OmnichannelMessaging\Application\Services\CompliancePresenter;
use Modules\OmnichannelMessaging\Application\Services\ThreadLabelResolver;
use Modules\OmnichannelMessaging\Application\Services\ThreadService;
use Modules\OmnichannelMessaging\Domain\Enums\ThreadStatus;
use Modules\OmnichannelMessaging\Http\Controllers\Concerns\RespondsWithPages;
use Modules\OmnichannelMessaging\Http\Requests\AssignThreadRequest;
use Modules\OmnichannelMessaging\Http\Requests\ChangeThreadStatusRequest;
use Modules\OmnichannelMessaging\Http\Requests\ReplyThreadRequest;
use Modules\OmnichannelMessaging\Http\Resources\ConsentResource;
use Modules\OmnichannelMessaging\Http\Resources\MessageResource;
use Modules\OmnichannelMessaging\Http\Resources\ThreadResource;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use OpenApi\Attributes as OA;

/**
 * The shared inbox: threads, their timeline, operator replies, assignment, status and the compliance panel of the customer.
 */
final class ThreadController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly ThreadService $threads, private readonly ThreadLabelResolver $labels) {}

    #[OA\Get(path: '/api/v1/omnichannel/threads', operationId: 'omnichannelThreadList', summary: 'Conversation threads of the inbox (filters: status, channel_type, assigned=all|unassigned|mine|<user id>, linked_entity_type, linked_entity_id, search)', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'Page of threads')])]
    public function index(Request $request, ListConversationThreadsQuery $query): JsonResponse
    {
        $page = $query->handle($request->query(), (string) $request->user()?->id, $this->perPage());

        return $this->pageResponse($page, $this->present($page->getCollection()->all()));
    }

    #[OA\Get(path: '/api/v1/omnichannel/threads/{id}', operationId: 'omnichannelThreadShow', summary: 'One conversation thread', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The thread'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse($this->present([$this->find($id)])[0]);
    }

    #[OA\Get(path: '/api/v1/omnichannel/threads/{id}/messages', operationId: 'omnichannelThreadMessages', summary: 'Timeline of a thread, oldest message first', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Page of messages')])]
    public function messages(string $id, GetConversationThreadMessagesQuery $query): JsonResponse
    {
        $page = $query->handle($this->find($id), $this->perPage(100));

        return $this->pageResponse($page, MessageResource::collection($page->getCollection())->resolve());
    }

    #[OA\Post(path: '/api/v1/omnichannel/threads/{id}/reply', operationId: 'omnichannelThreadReply', summary: 'Send a free-form operator reply inside an open conversation', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Reply queued'), new OA\Response(response: 422, description: 'Window closed or recipient opted out')])]
    public function reply(ReplyThreadRequest $request, string $id, SendOmnichannelFreeformReplyHandler $handler): JsonResponse
    {
        $log = $handler->handle(new SendOmnichannelFreeformReplyCommand($id, (string) $request->validated('body'), (string) $request->user()?->id));

        return $this->createdResponse(MessageResource::make($log), __('omnichannel_messages.reply_queued'));
    }

    #[OA\Post(path: '/api/v1/omnichannel/threads/{id}/assign', operationId: 'omnichannelThreadAssign', summary: 'Assign a thread to an operator, or release it with a null user', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The thread')])]
    public function assign(AssignThreadRequest $request, string $id): JsonResponse
    {
        $thread = $this->threads->assign($this->find($id), $request->validated('user_id'));

        return $this->successResponse($this->present([$thread->load(['contact', 'assignedUser', 'latestMessage'])])[0], __('omnichannel_messages.thread_assigned'));
    }

    #[OA\Post(path: '/api/v1/omnichannel/threads/{id}/status', operationId: 'omnichannelThreadStatus', summary: 'Open, resolve or archive a thread', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The thread')])]
    public function changeStatus(ChangeThreadStatusRequest $request, string $id): JsonResponse
    {
        $thread = $this->threads->changeStatus($this->find($id), ThreadStatus::from((string) $request->validated('status')));

        return $this->successResponse($this->present([$thread->load(['contact', 'assignedUser', 'latestMessage'])])[0], __('omnichannel_messages.thread_status_changed'));
    }

    #[OA\Post(path: '/api/v1/omnichannel/threads/{id}/read', operationId: 'omnichannelThreadRead', summary: 'Mark a thread as read', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The thread')])]
    public function read(string $id): JsonResponse
    {
        $thread = $this->threads->markRead($this->find($id));

        return $this->successResponse($this->present([$thread->load(['contact', 'assignedUser', 'latestMessage'])])[0]);
    }

    #[OA\Get(path: '/api/v1/omnichannel/threads/{id}/compliance', operationId: 'omnichannelThreadCompliance', summary: 'Consent and telecom compliance status of the customer of a thread (Swiss UCA/LCSl and nLPD, Italian AGCOM and GDPR)', security: self::SECURITY, tags: ['Omnichannel'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The compliance status')])]
    public function compliance(string $id, CompliancePresenter $presenter): JsonResponse
    {
        $data = $presenter->present($this->find($id));
        $data['consents'] = ConsentResource::collection($data['consents'])->resolve();

        return $this->successResponse($data);
    }

    #[OA\Get(path: '/api/v1/omnichannel/assignees', operationId: 'omnichannelAssignees', summary: 'Operators of the company a thread can be assigned to', security: self::SECURITY, tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'List of id and name')])]
    public function assignees(ListOmnichannelOperatorsQuery $query): JsonResponse
    {
        return $this->successResponse($query->handle());
    }

    private function find(string $id): ConversationThread
    {
        return ConversationThread::query()->with(['contact', 'assignedUser', 'latestMessage', 'account'])->findOrFail($id);
    }

    /**
     * @param  list<ConversationThread>  $threads
     * @return list<array<string, mixed>>
     */
    private function present(array $threads): array
    {
        $labels = $this->labels->labels($threads);

        return array_map(static fn (ConversationThread $thread): array => (new ThreadResource($thread, $labels[$thread->id] ?? null))->resolve(), $threads);
    }
}
