<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\CollaborationWorkspace\Application\Services\SlackEventRouter;
use Modules\CollaborationWorkspace\Application\Services\SlackInteractionRouter;
use Modules\CollaborationWorkspace\Application\Services\TeamsActivityRouter;
use OpenApi\Attributes as OA;
use stdClass;

/**
 * Public callbacks of Microsoft Teams (Bot Framework) and Slack. No user session: the Teams bearer JWT and the Slack signature were verified by the
 * middleware before any of these methods runs, and the person behind each click or message is mapped through a linked identity.
 */
final class WebhookController extends Controller
{
    #[OA\Post(path: '/api/webhooks/collaboration/teams/messages', operationId: 'collaborationTeamsMessages', summary: 'Bot Framework activities of Microsoft Teams: card actions (Action.Submit, adaptiveCard/action), link unfurling and Copilot chat (bearer JWT validated against the Bot Framework OpenID metadata)', tags: ['Collaboration Webhooks'], responses: [new OA\Response(response: 200, description: 'Processed'), new OA\Response(response: 401, description: 'Invalid bearer token')])]
    public function teams(Request $request, TeamsActivityRouter $router): JsonResponse
    {
        $result = $router->route((array) $request->json()->all(), $request->ip(), $request->userAgent());

        return response()->json($result['body'] ?? new stdClass, $result['status']);
    }

    #[OA\Post(path: '/api/webhooks/collaboration/slack/events', operationId: 'collaborationSlackEvents', summary: 'Slack Events API: URL verification, link_shared, app_mention and message.im (X-Slack-Signature HMAC-SHA256 with a 5 minute replay window)', tags: ['Collaboration Webhooks'], responses: [new OA\Response(response: 200, description: 'Processed'), new OA\Response(response: 401, description: 'Invalid signature')])]
    public function slackEvents(Request $request, SlackEventRouter $router): JsonResponse
    {
        return response()->json($router->route((array) $request->json()->all()));
    }

    #[OA\Post(path: '/api/webhooks/collaboration/slack/interactions', operationId: 'collaborationSlackInteractions', summary: 'Slack interactivity: Block Kit button actions and modal submissions of the approval cards (X-Slack-Signature)', tags: ['Collaboration Webhooks'], responses: [new OA\Response(response: 200, description: 'Processed'), new OA\Response(response: 401, description: 'Invalid signature')])]
    public function slackInteractions(Request $request, SlackInteractionRouter $router): JsonResponse
    {
        /** @var array<string, mixed> $payload */
        $payload = (array) json_decode((string) $request->input('payload', '{}'), true);

        return response()->json($router->route($payload, $request->ip(), $request->userAgent()) ?? new stdClass);
    }
}
