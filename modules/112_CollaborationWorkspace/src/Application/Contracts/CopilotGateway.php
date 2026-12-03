<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Contracts;

use App\Models\User;
use Modules\CollaborationWorkspace\Application\Dto\CopilotAnswer;

/**
 * The door to the ERP Copilot engine (Mod 095): a natural language question asked on behalf of one user of one company. The engine enforces the tenant and
 * the permissions of that user on every tool it runs.
 */
interface CopilotGateway
{
    public function ask(User $user, string $tenantId, string $prompt, string $locale): CopilotAnswer;
}
