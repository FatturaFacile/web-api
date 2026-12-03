<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\CollaborationWorkspace\Application\Commands\LinkCollaborationIdentityCommand;
use Modules\CollaborationWorkspace\Application\Commands\UnlinkCollaborationIdentityCommand;
use Modules\CollaborationWorkspace\Application\Handlers\LinkCollaborationIdentityHandler;
use Modules\CollaborationWorkspace\Application\Handlers\UnlinkCollaborationIdentityHandler;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Http\Requests\LinkIdentityRequest;
use Modules\CollaborationWorkspace\Http\Resources\IdentityResource;
use OpenApi\Attributes as OA;

/**
 * The link of the signed in user with a personal Teams, Slack or Google account (OAuth2 / OpenID Connect), needed to receive approval cards, preview
 * records and ask the Copilot in the chat.
 */
final class IdentityController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly CollaborationDictionary $dictionary,
    ) {}

    #[OA\Post(path: '/api/v1/collaboration/identity/link', operationId: 'collaborationIdentityLink', summary: 'Link the personal Teams, Slack or Google account with the code and state of the provider', security: self::SECURITY, tags: ['Collaboration'], responses: [new OA\Response(response: 200, description: 'The linked identity'), new OA\Response(response: 422, description: 'Invalid state or refused code')])]
    public function link(LinkIdentityRequest $request, LinkCollaborationIdentityHandler $handler): JsonResponse
    {
        $platform = PlatformType::fromSlug((string) $request->validated('platform')) ?? abort(404);

        $identity = $handler->handle(new LinkCollaborationIdentityCommand(
            (string) $this->tenants->getTenantId(), (string) $request->user()?->id, $platform, (string) $request->validated('code'), (string) $request->validated('state'),
        ));

        return $this->successResponse(IdentityResource::make($identity)->resolve(), $this->dictionary->message('COLLAB_WS.MSG.IDENTITY_LINKED'));
    }

    #[OA\Delete(path: '/api/v1/collaboration/identity/unlink/{platform}', operationId: 'collaborationIdentityUnlink', summary: 'Remove the link with the personal account, its tokens and its calendar bindings', security: self::SECURITY, tags: ['Collaboration'], parameters: [new OA\Parameter(name: 'platform', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['teams', 'slack', 'google']))], responses: [new OA\Response(response: 200, description: 'Unlinked')])]
    public function unlink(string $platform, UnlinkCollaborationIdentityHandler $handler): JsonResponse
    {
        $type = PlatformType::fromSlug($platform) ?? abort(404);
        $handler->handle(new UnlinkCollaborationIdentityCommand((string) request()->user()?->id, $type));

        return $this->successResponse(null, $this->dictionary->message('COLLAB_WS.MSG.IDENTITY_UNLINKED'));
    }
}
