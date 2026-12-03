<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Support;

use App\Models\User;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * Who is speaking and from where, handed to every intent handler. The tenant context is already switched to the tenant of the linking.
 */
final readonly class VoiceExecutionContext
{
    /**
     * @param  array<string, string|int|float|bool|null>  $slots
     */
    public function __construct(
        public User $user,
        public VoiceAssistantAccountLinking $linking,
        public VoicePlatform $platform,
        public VoiceLocale $locale,
        public string $sessionId,
        public array $slots,
        public bool $pinVerified,
        public ?string $utterance = null,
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

    public function tenantId(): string
    {
        return (string) $this->linking->tenant_id;
    }
}
