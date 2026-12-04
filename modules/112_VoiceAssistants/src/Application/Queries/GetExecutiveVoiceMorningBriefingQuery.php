<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Queries;

use App\Models\User;

/**
 * The executive briefing of the morning: liquidity, revenue of the month, overdue receivables, supplier payables due soon and the approvals waiting.
 */
final readonly class GetExecutiveVoiceMorningBriefingQuery
{
    public function __construct(public User $user) {}
}
