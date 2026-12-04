<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Models\User;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Zero trust on the role of the speaker: a voice command never opens more than the same person could do with a keyboard. Each intent needs the voice
 * module of its category and the access of the ERP module it works on (config/permissions.php). Executive briefing and pick-by-voice have their own
 * module keys, which the permissions voice-assistant.executive-briefing and voice-assistant.pick-by-voice grant.
 */
final class VoiceAccessGuard
{
    public const string MODULE = 'voice_assistant';

    public const string MODULE_ADMIN = 'voice_assistant_admin';

    public const string MODULE_BRIEFING = 'voice_executive_briefing';

    public const string MODULE_PICK = 'voice_pick_by_voice';

    public function __construct(private readonly ModuleAccessGate $gate) {}

    public function allows(User $user, string $tenantId, VoiceIntent $intent): bool
    {
        if (! $this->gate->allows($user, $tenantId, self::MODULE, 'read')) {
            return false;
        }

        foreach ($this->requirements($intent) as [$module, $access]) {
            if (! $this->gate->allows($user, $tenantId, $module, $access)) {
                return false;
            }
        }

        return true;
    }

    /**
     * @return list<array{0: string, 1: string}>
     */
    public function requirements(VoiceIntent $intent): array
    {
        return match ($intent) {
            VoiceIntent::ExecutiveMorningBriefing => [[self::MODULE_BRIEFING, 'read']],
            VoiceIntent::CheckCashLiquidity => [[self::MODULE_BRIEFING, 'read'], ['treasury', 'read']],
            VoiceIntent::CheckMonthlyRevenue, VoiceIntent::CheckOverdueInvoices => [[self::MODULE_BRIEFING, 'read'], ['invoicing', 'read']],
            VoiceIntent::ClockInOutAttendance => [['attendance_self', 'write']],
            VoiceIntent::StartJobOrderTimer, VoiceIntent::StopJobOrderTimer, VoiceIntent::LogJobOrderHours => [['projects', 'write']],
            VoiceIntent::CreateCrmVisitNote => [['crm', 'write']],
            VoiceIntent::CreateFieldServiceReportNote => [['service', 'write']],
            VoiceIntent::CheckItemStockAvailability => [['inventory', 'read']],
            VoiceIntent::GetNextPickByVoiceTask, VoiceIntent::ConfirmPickByVoiceTask => [[self::MODULE_PICK, 'write']],
            VoiceIntent::VerifySpokenSecurityPin => [],
        };
    }
}
