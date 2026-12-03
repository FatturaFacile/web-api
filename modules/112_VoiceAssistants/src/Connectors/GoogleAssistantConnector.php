<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Connectors;

use Illuminate\Http\Request;
use Modules\VoiceAssistants\Application\Services\VoiceSpeechRenderer;
use Modules\VoiceAssistants\Application\Support\VoiceRequest;
use Modules\VoiceAssistants\Application\Support\VoiceResponse;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * Google Assistant fulfillment (Conversational Actions and App Actions): the webhook handler name or the matched intent names the native intent, the
 * intent parameters are the slots, the conversation id is the session of the PIN challenge, and the access token of the linked account arrives in the
 * Authorization header. The answer carries the SSML speech, the plain text and, when the conversation is over, the END_CONVERSATION scene.
 */
final class GoogleAssistantConnector
{
    public function __construct(private readonly VoiceSpeechRenderer $renderer) {}

    /**
     * @param  array<string, mixed>  $payload
     */
    public function normalize(array $payload, Request $request): VoiceRequest
    {
        $locale = VoiceLocale::fromPlatformTag((string) (data_get($payload, 'user.locale') ?? data_get($payload, 'session.languageCode') ?? ''));
        $handler = (string) (data_get($payload, 'handler.name') ?? '');
        $matched = (string) (data_get($payload, 'intent.name') ?? '');
        $name = $handler !== '' ? $handler : $matched;
        $query = data_get($payload, 'intent.query');
        $sessionId = (string) (data_get($payload, 'session.id') ?? 'google-'.uniqid('', true));
        /** @var array{platform: VoicePlatform, locale: VoiceLocale, sessionId: string, accessToken: ?string, utterance?: ?string, deviceId: ?string, externalUserId: ?string, correlationId: string} $base */
        $base = [
            'platform' => VoicePlatform::GoogleAssistantAction,
            'locale' => $locale,
            'sessionId' => $sessionId,
            'accessToken' => $this->accessToken($payload, $request),
            'utterance' => is_string($query) && $query !== '' ? $query : null,
            'deviceId' => null,
            'externalUserId' => null,
            'correlationId' => (string) ($request->header('X-Request-Id') ?? ''),
        ];

        return match (true) {
            in_array($name, ['actions.intent.MAIN', 'welcome', 'launch'], true) => new VoiceRequest(...$base, type: VoiceRequest::TYPE_LAUNCH, intentName: $name),
            in_array($name, ['actions.intent.CANCEL', 'actions.intent.STOP', 'stop', 'cancel'], true) => new VoiceRequest(...$base, type: VoiceRequest::TYPE_STOP, intentName: $name),
            in_array($name, ['help', 'actions.intent.HELP'], true) => new VoiceRequest(...$base, type: VoiceRequest::TYPE_HELP, intentName: $name),
            VoiceIntent::resolve($name) !== null => $this->intentRequest($name, $payload, $base),
            default => new VoiceRequest(...$base, type: VoiceRequest::TYPE_FALLBACK, intentName: $name),
        };
    }

    /**
     * @return array<string, mixed>
     */
    public function respond(VoiceResponse $response, string $sessionId): array
    {
        $body = [
            'session' => ['id' => $sessionId, 'params' => new \stdClass],
            'prompt' => [
                'override' => true,
                'firstSimple' => ['speech' => $response->ssml, 'text' => $response->speech],
            ],
        ];

        if ($response->endSession) {
            $body['scene'] = ['name' => 'VoiceScene', 'next' => ['name' => 'actions.scene.END_CONVERSATION']];
        }

        return $body;
    }

    /**
     * The answer of a person whose Google account is not linked yet.
     *
     * @return array<string, mixed>
     */
    public function linkAccount(VoiceLocale $locale, string $sessionId): array
    {
        $rendered = $this->renderer->renderKey('error.link_account', $locale);

        return [
            'session' => ['id' => $sessionId, 'params' => new \stdClass],
            'prompt' => ['override' => true, 'firstSimple' => ['speech' => $rendered['ssml'], 'text' => $rendered['plain']]],
            'scene' => ['name' => 'VoiceScene', 'next' => ['name' => 'actions.scene.END_CONVERSATION']],
        ];
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array{platform: VoicePlatform, locale: VoiceLocale, sessionId: string, accessToken: ?string, utterance?: ?string, deviceId: ?string, externalUserId: ?string, correlationId: string}  $base
     */
    private function intentRequest(string $name, array $payload, array $base): VoiceRequest
    {
        $intent = VoiceIntent::resolve($name);
        $slots = [];

        foreach ((array) data_get($payload, 'intent.params', []) as $slot => $param) {
            $value = is_array($param) ? ($param['resolved'] ?? $param['original'] ?? null) : $param;

            if (is_scalar($value) && (string) $value !== '') {
                $slots[(string) $slot] = (string) $value;
            }
        }

        foreach ((array) data_get($payload, 'session.params', []) as $slot => $value) {
            if (! isset($slots[(string) $slot]) && is_scalar($value) && (string) $value !== '' && $slot !== 'access_token') {
                $slots[(string) $slot] = (string) $value;
            }
        }

        return new VoiceRequest(...$base, type: VoiceRequest::TYPE_INTENT, intent: $intent, intentName: $intent?->value, slots: $slots);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function accessToken(array $payload, Request $request): ?string
    {
        $bearer = $request->bearerToken();

        if ($bearer !== null && $bearer !== '') {
            return $bearer;
        }

        $token = data_get($payload, 'session.params.access_token') ?? data_get($payload, 'user.params.access_token');

        return is_string($token) && $token !== '' ? $token : null;
    }
}
