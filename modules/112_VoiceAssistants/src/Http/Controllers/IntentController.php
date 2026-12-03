<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\VoiceAssistants\Application\Commands\ProcessVoiceAssistantWebhookIntentCommand;
use Modules\VoiceAssistants\Application\Handlers\ProcessVoiceAssistantWebhookIntentHandler;
use Modules\VoiceAssistants\Application\Queries\GetVoiceManifestAndIntentsCatalogQuery;
use Modules\VoiceAssistants\Application\Services\PersonalDeviceRequestBuilder;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Http\Controllers\Concerns\RespondsWithPages;
use Modules\VoiceAssistants\Http\Requests\ExecuteIntentRequest;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Commands of the personal surfaces (Siri Shortcuts, Android App Actions, the Flutter client, the browser console) and the catalog of intents and
 * platform manifests. The caller is signed in with the regular session or token, so the linking is the one of the user on that surface.
 */
#[OA\SecurityScheme(securityScheme: 'voiceBearer', type: 'http', scheme: 'bearer', description: 'Opaque voice access token (prefix vat_) issued by the account linking or the pairing of a device. It only opens the voice device and webhook endpoints, never the rest of the API.')]
final class IntentController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'cookieAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/voice/intents/execute', operationId: 'voiceIntentExecute', summary: 'Execute a voice intent (or interpret an utterance) for the signed-in user: Siri Shortcuts, App Actions, in-app console', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'The spoken answer (speech, ssml, end_session, pin_required, data)'), new OA\Response(response: 422, description: 'Validation error')])]
    public function execute(ExecuteIntentRequest $request, PersonalDeviceRequestBuilder $builder, VoiceLinkingService $linkings, ProcessVoiceAssistantWebhookIntentHandler $handler, TenantContext $tenants): JsonResponse
    {
        $data = $request->validated();
        $platform = VoicePlatform::tryFrom((string) ($data['voice_platform'] ?? '')) ?? VoicePlatform::InAppVoiceWebRtc;
        $locale = VoiceLocale::tryFrom((string) ($data['locale'] ?? '')) ?? VoiceLocale::fromPlatformTag((string) config('voice_assistant.default_locale', 'it-CH'));
        $linking = $linkings->inAppLinking($request->user(), (string) $tenants->getTenantId(), $platform, $locale, $data['device_id'] ?? null);

        $response = $handler->handle(new ProcessVoiceAssistantWebhookIntentCommand($builder->build($data, $linking), $linking));

        return $this->successResponse($response->toArray(), $response->speech, Response::HTTP_OK, ['locale' => $locale->value, 'speech_tag' => $locale->speechTag()]);
    }

    #[OA\Post(path: '/api/v1/voice/device/intents/execute', operationId: 'voiceDeviceIntentExecute', summary: 'Execute a voice intent from a paired device with its voice access token (headsets, rugged scanners without a login)', security: [['voiceBearer' => []]], tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'The spoken answer'), new OA\Response(response: 401, description: 'Invalid voice token')])]
    public function deviceExecute(ExecuteIntentRequest $request, PersonalDeviceRequestBuilder $builder, VoiceLinkingService $linkings, ProcessVoiceAssistantWebhookIntentHandler $handler): JsonResponse
    {
        $linking = $linkings->resolveAccessToken($request->bearerToken());

        if ($linking === null) {
            return $this->problemDetailsResponse(__('voice_assistant.errors.token_title'), __('voice_assistant.errors.token_invalid'), Response::HTTP_UNAUTHORIZED);
        }

        $response = $handler->handle(new ProcessVoiceAssistantWebhookIntentCommand($builder->build($request->validated(), $linking), $linking));

        return $this->successResponse($response->toArray(), $response->speech, Response::HTTP_OK, ['locale' => $linking->locale->value]);
    }

    #[OA\Get(path: '/api/v1/voice/catalog/manifests', operationId: 'voiceCatalogManifests', summary: 'Siri App Intents metadata, Google actions.xml and shortcuts.xml, and the Alexa interaction model for it-IT, de-CH, fr-CH and en-US', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'Intents catalog with the manifests of the platforms')])]
    public function manifests(Request $request, GetVoiceManifestAndIntentsCatalogQuery $query): JsonResponse
    {
        $locale = VoiceLocale::tryFrom((string) $request->query('locale', ''));
        $platform = (string) $request->query('platform', '');
        $platforms = in_array($platform, ['alexa', 'siri', 'google'], true) ? [$platform] : null;

        return $this->successResponse($query->handle($locale, $platforms));
    }

    #[OA\Get(path: '/api/v1/voice/catalog/intents', operationId: 'voiceCatalogIntents', summary: 'The native intents with their slots, categories, PIN rules and localised sample utterances', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'Intents of the voice assistants')])]
    public function intents(Request $request, GetVoiceManifestAndIntentsCatalogQuery $query): JsonResponse
    {
        $locale = VoiceLocale::tryFrom((string) $request->query('locale', ''));

        return $this->successResponse($query->handle($locale, [])['intents']);
    }
}
