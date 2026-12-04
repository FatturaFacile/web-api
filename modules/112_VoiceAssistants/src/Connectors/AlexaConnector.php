<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Connectors;

use Modules\VoiceAssistants\Application\Services\VoiceSpeechRenderer;
use Modules\VoiceAssistants\Application\Support\VoiceRequest;
use Modules\VoiceAssistants\Application\Support\VoiceResponse;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * Alexa Skills Kit JSON v1.0: turns a LaunchRequest, IntentRequest or SessionEndedRequest into a normalised voice request, and a voice response into the
 * Alexa answer (SSML speech, reprompt, card and shouldEndSession). The built-in intents (help, cancel, stop, fallback) are mapped here, the custom ones
 * by the Alexa name of the native intent. Slots that carry an entity resolution use the resolved id ("in", "out", "warehouse").
 */
final class AlexaConnector
{
    public function __construct(private readonly VoiceSpeechRenderer $renderer) {}

    /**
     * @param  array<string, mixed>  $payload
     */
    public function normalize(array $payload): VoiceRequest
    {
        /** @var array<string, mixed> $request */
        $request = (array) ($payload['request'] ?? []);
        $locale = VoiceLocale::fromPlatformTag((string) ($request['locale'] ?? ''));
        $sessionId = (string) data_get($payload, 'session.sessionId', 'alexa-'.(string) ($request['requestId'] ?? uniqid('', true)));
        $deviceId = data_get($payload, 'context.System.device.deviceId');
        /** @var array{platform: VoicePlatform, locale: VoiceLocale, sessionId: string, accessToken: ?string, utterance?: ?string, deviceId: ?string, externalUserId: ?string, correlationId: string} $base */
        $base = [
            'platform' => VoicePlatform::AmazonAlexaSkill,
            'locale' => $locale,
            'sessionId' => $sessionId,
            'accessToken' => $this->accessToken($payload),
            'deviceId' => is_string($deviceId) ? $deviceId : null,
            'externalUserId' => (string) (data_get($payload, 'session.user.userId') ?? data_get($payload, 'context.System.user.userId') ?? ''),
            'correlationId' => (string) ($request['requestId'] ?? ''),
        ];

        return match ((string) ($request['type'] ?? '')) {
            'LaunchRequest' => new VoiceRequest(...$base, type: VoiceRequest::TYPE_LAUNCH),
            'SessionEndedRequest' => new VoiceRequest(...$base, type: VoiceRequest::TYPE_SESSION_ENDED),
            'IntentRequest' => $this->intentRequest($request, $base),
            default => new VoiceRequest(...$base, type: VoiceRequest::TYPE_FALLBACK),
        };
    }

    /**
     * @return array<string, mixed>
     */
    public function respond(VoiceResponse $response, VoiceLocale $locale): array
    {
        $body = [
            'outputSpeech' => ['type' => 'SSML', 'ssml' => $response->ssml],
            'shouldEndSession' => $response->endSession,
        ];

        if ($response->speech !== '') {
            $body['card'] = ['type' => 'Simple', 'title' => 'FatturaFacile', 'content' => $response->speech];
        }

        if (! $response->endSession && $response->reprompt !== null && $response->reprompt !== '') {
            $body['reprompt'] = ['outputSpeech' => ['type' => 'PlainText', 'text' => $response->reprompt]];
        }

        return ['version' => '1.0', 'sessionAttributes' => new \stdClass, 'response' => $body];
    }

    /**
     * The answer of a person who has not linked the account yet: the Alexa app shows the account linking card.
     *
     * @return array<string, mixed>
     */
    public function linkAccount(VoiceLocale $locale): array
    {
        $rendered = $this->renderer->renderKey('error.link_account', $locale);

        return [
            'version' => '1.0',
            'sessionAttributes' => new \stdClass,
            'response' => [
                'outputSpeech' => ['type' => 'SSML', 'ssml' => $rendered['ssml']],
                'card' => ['type' => 'LinkAccount'],
                'shouldEndSession' => true,
            ],
        ];
    }

    /**
     * @param  array<string, mixed>  $request
     * @param  array{platform: VoicePlatform, locale: VoiceLocale, sessionId: string, accessToken: ?string, utterance?: ?string, deviceId: ?string, externalUserId: ?string, correlationId: string}  $base
     */
    private function intentRequest(array $request, array $base): VoiceRequest
    {
        $name = (string) data_get($request, 'intent.name', '');

        switch ($name) {
            case 'AMAZON.HelpIntent':
                return new VoiceRequest(...$base, type: VoiceRequest::TYPE_HELP, intentName: $name);
            case 'AMAZON.CancelIntent':
            case 'AMAZON.StopIntent':
            case 'AMAZON.NavigateHomeIntent':
                return new VoiceRequest(...$base, type: VoiceRequest::TYPE_STOP, intentName: $name);
        }

        $intent = VoiceIntent::fromAlexaName($name);

        if ($intent === null) {
            return new VoiceRequest(...$base, type: VoiceRequest::TYPE_FALLBACK, intentName: $name);
        }

        return new VoiceRequest(...$base, type: VoiceRequest::TYPE_INTENT, intent: $intent, intentName: $intent->value, slots: $this->slots((array) data_get($request, 'intent.slots', [])));
    }

    /**
     * @param  array<string, mixed>  $slots
     * @return array<string, string>
     */
    private function slots(array $slots): array
    {
        $values = [];

        foreach ($slots as $key => $slot) {
            if (! is_array($slot)) {
                continue;
            }

            $name = (string) ($slot['name'] ?? $key);
            $resolved = $this->resolvedId($slot);
            $value = $resolved ?? ($slot['value'] ?? null);

            if (is_scalar($value) && (string) $value !== '') {
                $values[$name] = (string) $value;
            }
        }

        return $values;
    }

    /**
     * @param  array<string, mixed>  $slot
     */
    private function resolvedId(array $slot): ?string
    {
        foreach ((array) data_get($slot, 'resolutions.resolutionsPerAuthority', []) as $authority) {
            if (data_get($authority, 'status.code') === 'ER_SUCCESS_MATCH') {
                $id = data_get($authority, 'values.0.value.id');

                if (is_string($id) && $id !== '') {
                    return $id;
                }
            }
        }

        return null;
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function accessToken(array $payload): ?string
    {
        $token = data_get($payload, 'session.user.accessToken') ?? data_get($payload, 'context.System.user.accessToken');

        return is_string($token) && $token !== '' ? $token : null;
    }
}
