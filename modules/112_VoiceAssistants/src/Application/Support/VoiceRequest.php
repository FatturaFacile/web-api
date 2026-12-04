<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Support;

use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * A voice request after the platform payload (Alexa, Google, Siri, in-app) has been normalised: the same shape for every surface.
 */
final readonly class VoiceRequest
{
    public const string TYPE_LAUNCH = 'launch';

    public const string TYPE_INTENT = 'intent';

    public const string TYPE_HELP = 'help';

    public const string TYPE_STOP = 'stop';

    public const string TYPE_FALLBACK = 'fallback';

    public const string TYPE_SESSION_ENDED = 'session_ended';

    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     */
    public function __construct(
        public VoicePlatform $platform,
        public VoiceLocale $locale,
        public string $sessionId,
        public string $type = self::TYPE_INTENT,
        public ?VoiceIntent $intent = null,
        public ?string $intentName = null,
        public array $slots = [],
        public ?string $utterance = null,
        public ?string $accessToken = null,
        public ?string $deviceId = null,
        public ?string $externalUserId = null,
        public ?string $correlationId = null,
    ) {}

    public function slot(string $name): string|int|float|bool|null
    {
        return $this->slots[$name] ?? null;
    }

    public function slotString(string $name): ?string
    {
        $value = $this->slot($name);

        if ($value === null || is_bool($value)) {
            return null;
        }

        $text = trim((string) $value);

        return $text === '' ? null : $text;
    }

    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     */
    public function withIntent(VoiceIntent $intent, array $slots): self
    {
        return new self($this->platform, $this->locale, $this->sessionId, self::TYPE_INTENT, $intent, $intent->value, $slots, $this->utterance, $this->accessToken, $this->deviceId, $this->externalUserId, $this->correlationId);
    }
}
