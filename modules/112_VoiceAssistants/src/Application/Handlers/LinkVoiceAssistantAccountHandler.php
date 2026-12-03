<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\VoiceAssistants\Application\Commands\LinkVoiceAssistantAccountCommand;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

final class LinkVoiceAssistantAccountHandler
{
    public function __construct(private readonly VoiceLinkingService $linkings) {}

    public function handle(LinkVoiceAssistantAccountCommand $command): VoiceAssistantAccountLinking
    {
        return DB::transaction(fn (): VoiceAssistantAccountLinking => $this->linkings->link(
            $command->user,
            $command->tenantId,
            $command->platform,
            $command->locale,
            [
                'display_name' => $command->displayName,
                'device_fingerprint' => $command->deviceFingerprint,
                'allowed_voice_intents' => $command->allowedIntents,
            ],
        ));
    }
}
