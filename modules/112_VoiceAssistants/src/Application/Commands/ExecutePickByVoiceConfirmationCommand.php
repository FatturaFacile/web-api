<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Commands;

use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;

/**
 * Hands-free confirmation of a warehouse pick (Mod 056) or a shop-floor operation (Mod 064): the location check digits, the optional item barcode
 * suffix and the picked quantity are in the slots of the context.
 */
final readonly class ExecutePickByVoiceConfirmationCommand
{
    public function __construct(public VoiceExecutionContext $context) {}
}
