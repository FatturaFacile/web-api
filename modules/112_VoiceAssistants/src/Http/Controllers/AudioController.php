<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Str;
use Modules\VoiceAssistants\Application\Commands\TranscribeAndProcessVoiceAudioCommand;
use Modules\VoiceAssistants\Application\Handlers\TranscribeAndProcessVoiceAudioHandler;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Http\Controllers\Concerns\RespondsWithPages;
use Modules\VoiceAssistants\Http\Requests\TranscribeAudioRequest;
use Modules\VoiceAssistants\Speech\SpeechToTextException;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Audio of the in-app console and of the mobile client: speech to text with the configured provider, then the same pipeline as any voice command.
 */
final class AudioController extends Controller
{
    use RespondsWithPages;

    private const array SECURITY = [['bearerAuth' => [], 'cookieAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/voice/audio/transcribe-and-execute', operationId: 'voiceAudioTranscribeAndExecute', summary: 'Upload an audio clip (multipart): transcribe it (Whisper or Gemini), resolve the intent and execute it', security: self::SECURITY, tags: ['Voice Assistants'], responses: [new OA\Response(response: 200, description: 'The transcript and the spoken answer'), new OA\Response(response: 422, description: 'Validation error'), new OA\Response(response: 502, description: 'The speech to text provider failed')])]
    public function transcribeAndExecute(TranscribeAudioRequest $request, TranscribeAndProcessVoiceAudioHandler $handler, VoiceLinkingService $linkings, TenantContext $tenants): JsonResponse
    {
        $data = $request->validated();
        $platform = VoicePlatform::tryFrom((string) ($data['voice_platform'] ?? '')) ?? VoicePlatform::InAppVoiceWebRtc;
        $locale = VoiceLocale::tryFrom((string) ($data['locale'] ?? '')) ?? VoiceLocale::fromPlatformTag((string) config('voice_assistant.default_locale', 'it-CH'));
        $linking = $linkings->inAppLinking($request->user(), (string) $tenants->getTenantId(), $platform, $locale, $data['device_id'] ?? null);

        try {
            $result = $handler->handle(new TranscribeAndProcessVoiceAudioCommand(
                $request->file('audio'),
                $linking,
                $locale,
                (string) ($data['session_id'] ?? 'app-'.Str::uuid()),
                $data['correlation_id'] ?? null,
            ));
        } catch (SpeechToTextException $exception) {
            $status = $exception->errorCode === 'not_configured' ? Response::HTTP_SERVICE_UNAVAILABLE : Response::HTTP_BAD_GATEWAY;

            return $this->problemDetailsResponse(__('voice_assistant.errors.stt_title'), __('voice_assistant.errors.stt_'.$exception->errorCode), $status);
        }

        return $this->successResponse(
            ['transcript' => $result['transcript']] + $result['response']->toArray(),
            $result['response']->speech,
            Response::HTTP_OK,
            ['provider' => $result['provider'], 'locale' => $locale->value, 'speech_tag' => $locale->speechTag()],
        );
    }
}
