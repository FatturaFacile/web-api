<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\VoiceAssistants\Application\Queries\GetVoiceCommandExecutionLogsQuery;
use Modules\VoiceAssistants\Application\Services\VoiceActorScope;
use Modules\VoiceAssistants\Http\Controllers\Concerns\RespondsWithPages;
use Modules\VoiceAssistants\Http\Resources\ExecutionLogResource;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpKernel\Exception\AccessDeniedHttpException;

/**
 * The audit viewer of the voice commands: a user sees their own commands, a voice administrator those of the whole company.
 */
final class LogController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'cookieAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly VoiceActorScope $scope) {}

    #[OA\Get(path: '/api/v1/voice/logs', operationId: 'voiceLogList', summary: 'Voice command execution log, filterable by platform, intent, user, status (success, blocked_pin_required, failed) and date range', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'Page of executed voice commands')])]
    public function index(Request $request, GetVoiceCommandExecutionLogsQuery $query): JsonResponse
    {
        $user = $request->user();
        $page = $query->handle($request->query(), $this->perPage(25), (string) $user?->id, $user !== null && $this->scope->isAdmin($user));

        return $this->pageResponse($page, ExecutionLogResource::collection(collect($page->items()))->resolve());
    }

    #[OA\Get(path: '/api/v1/voice/logs/{id}', operationId: 'voiceLogShow', summary: 'One executed voice command with its slots and the spoken answer', security: self::SECURITY, tags: ['Voice Assistants'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The log entry'), new OA\Response(response: 403, description: 'Not yours'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(Request $request, string $id): JsonResponse
    {
        $user = $request->user();
        $log = VoiceCommandExecutionLog::query()->with('user:id,name,email')->findOrFail($id);

        if ((string) $log->user_id !== (string) $user?->id && ($user === null || ! $this->scope->isAdmin($user))) {
            throw new AccessDeniedHttpException(__('voice_assistant.errors.not_your_log'));
        }

        return $this->successResponse(ExecutionLogResource::make($log));
    }
}
