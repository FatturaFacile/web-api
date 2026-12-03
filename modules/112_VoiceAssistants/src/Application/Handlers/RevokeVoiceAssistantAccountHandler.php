<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\VoiceAssistants\Application\Commands\RevokeVoiceAssistantAccountCommand;
use Modules\VoiceAssistants\Application\Services\VoiceLinkingService;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

final class RevokeVoiceAssistantAccountHandler
{
    public function __construct(private readonly VoiceLinkingService $linkings) {}

    public function handle(RevokeVoiceAssistantAccountCommand $command): VoiceAssistantAccountLinking
    {
        return DB::transaction(fn (): VoiceAssistantAccountLinking => $this->linkings->revoke($command->linking, $command->actorId));
    }
}
