<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\CollaborationWorkspace\Application\Commands\ConnectCollaborationWorkspaceCommand;
use Modules\CollaborationWorkspace\Application\Commands\DisconnectCollaborationWorkspaceCommand;
use Modules\CollaborationWorkspace\Application\Commands\LinkCollaborationIdentityCommand;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Application\Exceptions\CollaborationException;
use Modules\CollaborationWorkspace\Application\Handlers\ConnectCollaborationWorkspaceHandler;
use Modules\CollaborationWorkspace\Application\Handlers\DisconnectCollaborationWorkspaceHandler;
use Modules\CollaborationWorkspace\Application\Handlers\LinkCollaborationIdentityHandler;
use Modules\CollaborationWorkspace\Application\Queries\BuildOAuthAuthorizeUrlQuery;
use Modules\CollaborationWorkspace\Application\Queries\GetCollaborationIntegrationStatusQuery;
use Modules\CollaborationWorkspace\Application\Services\ChatPlatforms;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Http\Requests\OAuthRequest;
use Modules\CollaborationWorkspace\Http\Requests\UpdateIntegrationRequest;
use Modules\CollaborationWorkspace\Http\Resources\CalendarBindingResource;
use Modules\CollaborationWorkspace\Http\Resources\IdentityResource;
use Modules\CollaborationWorkspace\Http\Resources\IntegrationResource;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use OpenApi\Attributes as OA;

/**
 * Teams, Slack and Google Workspace of the company: the status for the screen, the OAuth2 connection (authorize URL and callback) and the administration of a
 * connected workspace (alerts channel, health check, disconnect).
 */
final class IntegrationController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly CollaborationDictionary $dictionary,
    ) {}

    #[OA\Get(path: '/api/v1/collaboration/status', operationId: 'collaborationStatus', summary: 'Workspaces of the company, platforms available, accounts and calendar bindings of the user', security: self::SECURITY, tags: ['Collaboration'], responses: [new OA\Response(response: 200, description: 'Integration status')])]
    public function status(GetCollaborationIntegrationStatusQuery $query): JsonResponse
    {
        $status = $query->handle((string) request()->user()?->id);

        return $this->successResponse([
            'integrations' => IntegrationResource::collection($status['integrations'])->resolve(),
            'identities' => IdentityResource::collection($status['identities'])->resolve(),
            'calendar_bindings' => CalendarBindingResource::collection($status['calendar_bindings'])->resolve(),
            'platforms' => $status['platforms'],
        ]);
    }

    #[OA\Post(path: '/api/v1/collaboration/oauth/{platform}/authorize-url', operationId: 'collaborationOAuthAuthorizeUrl', summary: 'Provider consent URL with an anti CSRF state (purpose workspace for administrators, identity for a personal link)', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'platform', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['teams', 'slack', 'google']))], responses: [new OA\Response(response: 200, description: 'authorize_url, state and redirect_uri'), new OA\Response(response: 403, description: 'Administrators only for a workspace')])]
    public function authorizeUrl(OAuthRequest $request, string $platform, BuildOAuthAuthorizeUrlQuery $query): JsonResponse
    {
        return $this->successResponse($query->handle((string) $this->tenants->getTenantId(), (string) $request->user()?->id, $this->platform($platform), $request->purpose()));
    }

    #[OA\Post(path: '/api/v1/collaboration/oauth/{platform}/callback', operationId: 'collaborationOAuthCallback', summary: 'Finish the OAuth2 consent: exchange the code (state is single use) and connect the workspace or link the personal account', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'platform', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['teams', 'slack', 'google']))], responses: [new OA\Response(response: 200, description: 'The connected workspace or the linked identity'), new OA\Response(response: 422, description: 'Invalid state or refused code')])]
    public function callback(OAuthRequest $request, string $platform, ConnectCollaborationWorkspaceHandler $connect, LinkCollaborationIdentityHandler $link): JsonResponse
    {
        $type = $this->platform($platform);
        $tenantId = (string) $this->tenants->getTenantId();
        $userId = (string) $request->user()?->id;

        if ($request->purpose() === OAuthPurpose::Identity) {
            $identity = $link->handle(new LinkCollaborationIdentityCommand($tenantId, $userId, $type, (string) $request->input('code'), (string) $request->input('state')));

            return $this->successResponse(['purpose' => 'identity', 'identity' => IdentityResource::make($identity)->resolve()], $this->dictionary->message('COLLAB_WS.MSG.IDENTITY_LINKED'));
        }

        $integration = $connect->handle(new ConnectCollaborationWorkspaceCommand($tenantId, $userId, $type, (string) $request->input('code'), (string) $request->input('state')));

        return $this->successResponse(['purpose' => 'workspace', 'integration' => IntegrationResource::make($integration)->resolve()], $this->dictionary->message('COLLAB_WS.MSG.WORKSPACE_CONNECTED'));
    }

    #[OA\Patch(path: '/api/v1/collaboration/integrations/{id}', operationId: 'collaborationIntegrationUpdate', summary: 'Choose the channel that receives the alerts of the company', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The integration')])]
    public function update(UpdateIntegrationRequest $request, string $id): JsonResponse
    {
        $integration = CollaborationWorkspaceIntegration::query()->findOrFail($id);
        $integration->forceFill(['default_alerts_channel_id' => $request->validated('default_alerts_channel_id'), 'updated_by' => $request->user()?->id])->save();

        return $this->successResponse(IntegrationResource::make($integration)->resolve(), $this->dictionary->message('COLLAB_WS.MSG.INTEGRATION_UPDATED'));
    }

    #[OA\Get(path: '/api/v1/collaboration/integrations/{id}/channels', operationId: 'collaborationIntegrationChannels', summary: 'Channels of the workspace that can receive the alerts', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'List of id and name')])]
    public function channels(string $id, ChatPlatforms $platforms): JsonResponse
    {
        $integration = CollaborationWorkspaceIntegration::query()->findOrFail($id);

        if (! $integration->platform_type->isChat()) {
            return $this->successResponse([]);
        }

        try {
            return $this->successResponse($platforms->client($integration->platform_type)->channels($integration));
        } catch (ChatPlatformException $exception) {
            report($exception);

            throw CollaborationException::because('platform_unreachable', 'COLLAB_WS.ERR.PLATFORM_UNREACHABLE', 502);
        }
    }

    #[OA\Post(path: '/api/v1/collaboration/integrations/{id}/health-check', operationId: 'collaborationIntegrationHealthCheck', summary: 'Check that the stored credentials still work', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The integration with its health')])]
    public function healthCheck(string $id, ChatPlatforms $platforms): JsonResponse
    {
        $integration = CollaborationWorkspaceIntegration::query()->findOrFail($id);
        $health = $integration->platform_type->isChat() ? $platforms->client($integration->platform_type)->health($integration) : ['ok' => $integration->is_active, 'error' => null];

        $integration->forceFill(['last_health_check_at' => now(), 'last_health_status' => $health['ok'] ? 'healthy' : 'failing', 'last_health_error' => $health['error']])->save();

        return $this->successResponse(IntegrationResource::make($integration)->resolve());
    }

    #[OA\Delete(path: '/api/v1/collaboration/integrations/{id}', operationId: 'collaborationIntegrationDelete', summary: 'Disconnect a workspace: tokens erased, pending cards closed', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Disconnected')])]
    public function destroy(string $id, DisconnectCollaborationWorkspaceHandler $handler): JsonResponse
    {
        $handler->handle(new DisconnectCollaborationWorkspaceCommand($id, (string) request()->user()?->id));

        return $this->successResponse(null, $this->dictionary->message('COLLAB_WS.MSG.WORKSPACE_DISCONNECTED'));
    }

    private function platform(string $slug): PlatformType
    {
        return PlatformType::fromSlug($slug) ?? abort(404);
    }
}
