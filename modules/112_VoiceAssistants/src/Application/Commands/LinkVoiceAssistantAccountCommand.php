<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Commands;

use App\Models\User;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;

/**
 * Links a voice surface (an Alexa device, a phone for Siri Shortcuts or App Actions, the browser console) to the signed-in user.
 */
final readonly class LinkVoiceAssistantAccountCommand
{
    /**
     * @param  list<string>|null  $allowedIntents  null leaves every configurable intent allowed
     */
    public function __construct(
        public User $user,
        public string $tenantId,
        public VoicePlatform $platform,
        public VoiceLocale $locale,
        public ?string $displayName = null,
        public ?string $deviceFingerprint = null,
        public ?array $allowedIntents = null,
    ) {}
}
