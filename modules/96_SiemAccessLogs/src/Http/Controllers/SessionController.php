<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\SiemAccessLogs\Application\Commands\RevokeActiveUserSessionCommand;
use Modules\SiemAccessLogs\Application\Commands\RevokeActiveUserSessionHandler;
use Modules\SiemAccessLogs\Application\Commands\RevokeAllTenantSessionsCommand;
use Modules\SiemAccessLogs\Application\Commands\RevokeAllTenantSessionsHandler;
use Modules\SiemAccessLogs\Application\Queries\GetActiveSessionsByTenantHandler;
use Modules\SiemAccessLogs\Application\Queries\GetActiveSessionsByTenantQuery;
use Modules\SiemAccessLogs\Application\Services\UserDirectory;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;
use Modules\SiemAccessLogs\Http\Controllers\Concerns\InteractsWithSiem;
use Modules\SiemAccessLogs\Http\Requests\RevokeAllSessionsRequest;
use Modules\SiemAccessLogs\Http\Requests\SessionListRequest;
use Modules\SiemAccessLogs\Http\Resources\SessionResource;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use OpenApi\Attributes as OA;

/**
 * Active sessions: the own devices of a user (self service) and every session of the tenant (administrators).
 */
final class SessionController extends Controller
{
    use ApiResponse;
    use InteractsWithSiem;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/security/me/sessions', operationId: 'siemMySessions', summary: 'Own active sessions (devices) with the current one flagged', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Sessions')])]
    public function mine(SessionListRequest $request, GetActiveSessionsByTenantHandler $handler, UserDirectory $directory): JsonResponse
    {
        $actor = $this->actor($request);

        return $this->listing($request, $handler, $directory, (string) $actor->getKey());
    }

    #[OA\Delete(path: '/api/v1/security/me/sessions/{id}', operationId: 'siemRevokeMySession', summary: 'Ends one of the own sessions', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Revoked')])]
    public function revokeMine(string $id, SessionListRequest $request, RevokeActiveUserSessionHandler $handler): JsonResponse
    {
        $session = $handler->handle(new RevokeActiveUserSessionCommand($id, $this->tenantId(), (string) $this->actor($request)->getKey(), false, $request->ip(), $request->userAgent()));

        return $this->successResponse(new SessionResource($session, null, $this->currentSessionId($request)), $this->message('session_revoked'));
    }

    #[OA\Post(path: '/api/v1/security/me/sessions/revoke-all', operationId: 'siemRevokeMyDevices', summary: 'Disconnects all the own devices', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Revoked')])]
    public function revokeAllMine(RevokeAllSessionsRequest $request, RevokeAllTenantSessionsHandler $handler): JsonResponse
    {
        $actorId = (string) $this->actor($request)->getKey();
        $count = $handler->handle(new RevokeAllTenantSessionsCommand($this->tenantId(), $actorId, $actorId, $this->exceptCurrent($request), $request->ip(), $request->userAgent()));

        return $this->successResponse(['revoked' => $count], $this->message('sessions_revoked'));
    }

    #[OA\Get(path: '/api/v1/security/sessions', operationId: 'siemSessionsIndex', summary: 'Sessions of the tenant (filter by user, platform, ip, status)', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Sessions')])]
    public function index(SessionListRequest $request, GetActiveSessionsByTenantHandler $handler, UserDirectory $directory): JsonResponse
    {
        return $this->listing($request, $handler, $directory, null);
    }

    #[OA\Delete(path: '/api/v1/security/sessions/{id}', operationId: 'siemSessionsRevoke', summary: 'Ends any session of the tenant', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Revoked')])]
    public function revoke(string $id, SessionListRequest $request, RevokeActiveUserSessionHandler $handler): JsonResponse
    {
        $session = $handler->handle(new RevokeActiveUserSessionCommand($id, $this->tenantId(), (string) $this->actor($request)->getKey(), true, $request->ip(), $request->userAgent()));

        return $this->successResponse(new SessionResource($session, null, $this->currentSessionId($request)), $this->message('session_revoked'));
    }

    #[OA\Post(path: '/api/v1/security/sessions/revoke-all', operationId: 'siemSessionsRevokeAll', summary: 'Disconnects every device of the tenant, or of one user', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Revoked')])]
    public function revokeAll(RevokeAllSessionsRequest $request, RevokeAllTenantSessionsHandler $handler): JsonResponse
    {
        $count = $handler->handle(new RevokeAllTenantSessionsCommand(
            $this->tenantId(),
            (string) $this->actor($request)->getKey(),
            $request->validated('user_id'),
            $this->exceptCurrent($request),
            $request->ip(),
            $request->userAgent(),
        ));

        return $this->successResponse(['revoked' => $count], $this->message('sessions_revoked'));
    }

    private function listing(SessionListRequest $request, GetActiveSessionsByTenantHandler $handler, UserDirectory $directory, ?string $forcedUserId): JsonResponse
    {
        $page = $handler->handle(new GetActiveSessionsByTenantQuery(
            tenantId: $this->tenantId(),
            userId: $forcedUserId ?? $request->validated('user_id'),
            platform: ClientPlatform::tryFrom((string) $request->validated('client_platform')),
            ipAddress: $request->validated('ip_address'),
            status: (string) ($request->validated('status') ?? 'active'),
            page: (int) ($request->validated('page') ?? 1),
            perPage: (int) ($request->validated('per_page') ?? 25),
        ));

        $users = $directory->lookup($page->getCollection()->pluck('user_id'));
        $current = $this->currentSessionId($request);
        $items = $page->getCollection()->map(fn (ActiveUserSession $session): SessionResource => new SessionResource($session, $users[$session->user_id] ?? null, $current));

        return $this->paged($page, $items);
    }

    private function exceptCurrent(RevokeAllSessionsRequest $request): ?string
    {
        return (bool) ($request->validated('except_current') ?? true) ? $this->currentSessionId($request) : null;
    }
}
