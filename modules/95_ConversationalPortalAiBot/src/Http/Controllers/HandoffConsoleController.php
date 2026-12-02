<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\ConversationalPortalAiBot\Application\Services\ChatSessionService;
use Modules\ConversationalPortalAiBot\Application\Services\HandoffService;
use Modules\ConversationalPortalAiBot\Application\Services\OperatorConsoleService;
use Modules\ConversationalPortalAiBot\Http\Controllers\Concerns\InteractsWithChatbot;
use Modules\ConversationalPortalAiBot\Http\Requests\OperatorReplyRequest;
use Modules\ConversationalPortalAiBot\Http\Requests\ResolveHandoffRequest;
use Modules\ConversationalPortalAiBot\Http\Resources\HandoffResource;
use Modules\ConversationalPortalAiBot\Http\Resources\OperatorMessageResource;
use Modules\ConversationalPortalAiBot\Http\Resources\SessionResource;
use Modules\ConversationalPortalAiBot\Http\Resources\ToolAuditResource;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;
use OpenApi\Attributes as OA;

/**
 * Back-office handoff desk of the customer care: the queue, the dossier with the AI summary and the audited tool calls, claiming a handoff, replying into
 * the live chat and resolving it.
 */
final class HandoffConsoleController extends Controller
{
    use ApiResponse;
    use InteractsWithChatbot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/portal-chatbot/handoffs', operationId: 'chatbotHandoffsIndex', summary: 'Handoff queue (open ones by default; filter by status, priority, mine)', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Handoffs')])]
    public function index(Request $request, HandoffService $service): JsonResponse
    {
        Gate::authorize('viewAny', HumanAgentHandoff::class);

        $page = $service->list([
            'status' => $request->query('status'),
            'priority' => $request->query('priority'),
            'mine' => $request->boolean('mine'),
        ], $this->userId(), $this->perPage());

        return $this->paged($page, HandoffResource::class);
    }

    #[OA\Get(path: '/api/v1/portal-chatbot/handoffs/{id}', operationId: 'chatbotHandoffsShow', summary: 'Handoff dossier: summary, account, transcript and tool audit', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function show(string $id, OperatorConsoleService $console): JsonResponse
    {
        $dossier = $console->dossier($id);
        Gate::authorize('view', $dossier['handoff']);

        return $this->successResponse([
            'handoff' => new HandoffResource($dossier['handoff']),
            'session' => new SessionResource($dossier['session']),
            'party' => $dossier['party'],
            'messages' => OperatorMessageResource::collection($dossier['messages']),
            'tool_calls' => ToolAuditResource::collection($dossier['tool_calls']),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/portal-chatbot/handoffs/{id}/messages', operationId: 'chatbotHandoffsMessages', summary: 'Poll the live transcript of a handoff after a sequence number', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Messages')])]
    public function messages(Request $request, string $id, HandoffService $service, ChatSessionService $sessions): JsonResponse
    {
        $handoff = $service->find($id);
        Gate::authorize('view', $handoff);

        $messages = $sessions->messagesAfter($service->session($handoff), max(0, (int) $request->query('after', 0)));

        return $this->successResponse(OperatorMessageResource::collection($messages), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/portal-chatbot/handoffs/{id}/claim', operationId: 'chatbotHandoffsClaim', summary: 'Take over a handoff', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Handoff')])]
    public function claim(string $id, HandoffService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new HandoffResource($service->claim($id, (string) $this->userId())), $this->message('handoff_claimed'));
    }

    #[OA\Post(path: '/api/v1/portal-chatbot/handoffs/{id}/reply', operationId: 'chatbotHandoffsReply', summary: 'Send an operator message into the live chat', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 201, description: 'Message')])]
    public function reply(OperatorReplyRequest $request, string $id, HandoffService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->createdResponse(new OperatorMessageResource($service->reply($id, (string) $this->userId(), (string) $request->validated('message'))), $this->message('reply_sent'));
    }

    #[OA\Post(path: '/api/v1/portal-chatbot/handoffs/{id}/resolve', operationId: 'chatbotHandoffsResolve', summary: 'Resolve and close a handoff', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Handoff')])]
    public function resolve(ResolveHandoffRequest $request, string $id, HandoffService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new HandoffResource($service->resolve($id, (string) $this->userId(), $request->validated('note'))), $this->message('handoff_resolved'));
    }
}
