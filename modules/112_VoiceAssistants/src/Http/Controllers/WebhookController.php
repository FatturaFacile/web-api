<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\VoiceAssistants\Application\Commands\ProcessVoiceAssistantWebhookIntentCommand;
use Modules\VoiceAssistants\Application\Handlers\ProcessVoiceAssistantWebhookIntentHandler;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Application\Support\VoiceRequest;
use Modules\VoiceAssistants\Connectors\AlexaConnector;
use Modules\VoiceAssistants\Connectors\GoogleAssistantConnector;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The public webhooks of the smart speakers. Alexa requests are authenticated by their signature (middleware) and by the OAuth access token of the
 * linked account; Google fulfillment by the access token (and an optional shared secret). A request without a valid token gets the account linking
 * answer of the platform, never data.
 */
final class WebhookController extends Controller
{
    public function __construct(
        private readonly VoiceLinkingService $linkings,
        private readonly ProcessVoiceAssistantWebhookIntentHandler $handler,
    ) {}

    #[OA\Post(path: '/api/v1/voice/webhooks/alexa', operationId: 'voiceAlexaWebhook', summary: 'Alexa Skills Kit endpoint (JSON v1.0): LaunchRequest, IntentRequest, SessionEndedRequest and the built-in intents', security: [], tags: ['Voice Webhooks'], responses: [new OA\Response(response: 200, description: 'Alexa response with SSML speech and shouldEndSession'), new OA\Response(response: 400, description: 'Invalid signature or timestamp')])]
    public function alexa(Request $request, AlexaConnector $alexa): JsonResponse
    {
        $voiceRequest = $alexa->normalize($request->json()->all());
        $linking = $this->linkings->resolveAccessToken($voiceRequest->accessToken);

        if ($linking === null || $linking->voice_platform !== VoicePlatform::AmazonAlexaSkill) {
            return response()->json($voiceRequest->type === VoiceRequest::TYPE_SESSION_ENDED
                ? ['version' => '1.0', 'response' => new \stdClass]
                : $alexa->linkAccount($voiceRequest->locale));
        }

        $response = $this->handler->handle(new ProcessVoiceAssistantWebhookIntentCommand($voiceRequest, $linking));

        return response()->json($alexa->respond($response, $voiceRequest->locale));
    }

    #[OA\Post(path: '/api/v1/voice/webhooks/google-assistant', operationId: 'voiceGoogleAssistantWebhook', summary: 'Google Assistant fulfillment (Conversational Actions and App Actions webhook)', security: [], tags: ['Voice Webhooks'], responses: [new OA\Response(response: 200, description: 'Fulfillment response with SSML speech'), new OA\Response(response: 401, description: 'Invalid webhook secret')])]
    public function google(Request $request, GoogleAssistantConnector $google): JsonResponse
    {
        $voiceRequest = $google->normalize($request->json()->all(), $request);
        $linking = $this->linkings->resolveAccessToken($voiceRequest->accessToken);

        if ($linking === null || $linking->voice_platform !== VoicePlatform::GoogleAssistantAction) {
            return response()->json($google->linkAccount($voiceRequest->locale, $voiceRequest->sessionId), Response::HTTP_OK);
        }

        $response = $this->handler->handle(new ProcessVoiceAssistantWebhookIntentCommand($voiceRequest, $linking));

        return response()->json($google->respond($response, $voiceRequest->sessionId));
    }
}
