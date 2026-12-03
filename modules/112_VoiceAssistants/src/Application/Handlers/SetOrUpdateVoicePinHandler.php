<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\VoiceAssistants\Application\Commands\SetOrUpdateVoicePinCommand;
use Modules\VoiceAssistants\Application\Services\VoicePinService;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

final class SetOrUpdateVoicePinHandler
{
    public function __construct(private readonly VoicePinService $pins) {}

    public function handle(SetOrUpdateVoicePinCommand $command): VoiceAssistantAccountLinking
    {
        return DB::transaction(fn (): VoiceAssistantAccountLinking => $command->pin === null
            ? $this->pins->reset($command->linking)
            : $this->pins->set($command->linking, $command->pin));
    }
}
