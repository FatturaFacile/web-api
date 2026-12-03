<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Domain\Enums;

/**
 * The voice surfaces that can be linked to a user. Smart speakers (Alexa, Google) are shared ambient devices: every sensitive intent there is behind the
 * personal Voice PIN. A personal phone (Siri Shortcuts, the in-app console) is already behind the OAuth token of the user.
 */
enum VoicePlatform: string
{
    case AmazonAlexaSkill = 'amazon_alexa_skill';
    case GoogleAssistantAction = 'google_assistant_action';
    case AppleSiriAppShortcuts = 'apple_siri_app_shortcuts';
    case InAppVoiceWebRtc = 'in_app_voice_webrtc';

    public function isSharedDevice(): bool
    {
        return match ($this) {
            self::AmazonAlexaSkill, self::GoogleAssistantAction => true,
            self::AppleSiriAppShortcuts, self::InAppVoiceWebRtc => false,
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $platform): string => $platform->value, self::cases());
    }
}
