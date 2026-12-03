<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Domain\Enums;

use Illuminate\Support\Str;

/**
 * The native intents of the voice assistants. The case value is the canonical name used by the REST API, the Siri intents and the Google actions; the
 * Alexa interaction model uses the studly name with the "Intent" suffix (ExecutiveMorningBriefingIntent).
 */
enum VoiceIntent: string
{
    case ExecutiveMorningBriefing = 'executive_morning_briefing';
    case CheckCashLiquidity = 'check_cash_liquidity';
    case CheckMonthlyRevenue = 'check_monthly_revenue';
    case CheckOverdueInvoices = 'check_overdue_invoices';
    case ClockInOutAttendance = 'clock_in_out_attendance';
    case StartJobOrderTimer = 'start_job_order_timer';
    case StopJobOrderTimer = 'stop_job_order_timer';
    case LogJobOrderHours = 'log_job_order_hours';
    case CreateCrmVisitNote = 'create_crm_visit_note';
    case CreateFieldServiceReportNote = 'create_field_service_report_note';
    case CheckItemStockAvailability = 'check_item_stock_availability';
    case GetNextPickByVoiceTask = 'get_next_pick_by_voice_task';
    case ConfirmPickByVoiceTask = 'confirm_pick_by_voice_task';
    case VerifySpokenSecurityPin = 'verify_spoken_security_pin';

    public function category(): VoiceIntentCategory
    {
        return match ($this) {
            self::ExecutiveMorningBriefing, self::CheckCashLiquidity, self::CheckMonthlyRevenue, self::CheckOverdueInvoices => VoiceIntentCategory::ExecutiveFinance,
            self::ClockInOutAttendance, self::StartJobOrderTimer, self::StopJobOrderTimer, self::LogJobOrderHours => VoiceIntentCategory::TimeAttendance,
            self::CreateCrmVisitNote, self::CreateFieldServiceReportNote, self::CheckItemStockAvailability => VoiceIntentCategory::CrmService,
            self::GetNextPickByVoiceTask, self::ConfirmPickByVoiceTask => VoiceIntentCategory::WarehousePick,
            self::VerifySpokenSecurityPin => VoiceIntentCategory::Security,
        };
    }

    /**
     * Financial, salary-like or otherwise confidential data that is never read out without the Voice PIN, on any platform.
     */
    public function isFinancial(): bool
    {
        return $this->category() === VoiceIntentCategory::ExecutiveFinance;
    }

    public function isWrite(): bool
    {
        return match ($this) {
            self::ClockInOutAttendance, self::StartJobOrderTimer, self::StopJobOrderTimer, self::LogJobOrderHours,
            self::CreateCrmVisitNote, self::CreateFieldServiceReportNote, self::ConfirmPickByVoiceTask => true,
            default => false,
        };
    }

    /**
     * Zero trust: the financial intents always need a verified PIN; every other business intent needs it on a shared ambient device. Confirming a pick
     * is the exception handled by the intent itself, where the check digit read by the operator is the proof of presence.
     */
    public function requiresPin(VoicePlatform $platform): bool
    {
        return match ($this) {
            self::VerifySpokenSecurityPin, self::ConfirmPickByVoiceTask => false,
            self::CheckItemStockAvailability => false,
            default => $this->isFinancial() || $platform->isSharedDevice(),
        };
    }

    /**
     * The Alexa interaction model name of the intent.
     */
    public function alexaName(): string
    {
        return Str::studly($this->value).'Intent';
    }

    /**
     * Permission of the tenant_user pivot that is needed on top of the module access, when the intent has one of its own.
     */
    public function requiredPermission(): ?string
    {
        return match ($this) {
            self::ExecutiveMorningBriefing => 'voice-assistant.executive-briefing',
            self::GetNextPickByVoiceTask, self::ConfirmPickByVoiceTask => 'voice-assistant.pick-by-voice',
            default => null,
        };
    }

    public static function fromAlexaName(string $name): ?self
    {
        foreach (self::cases() as $case) {
            if ($case->alexaName() === $name) {
                return $case;
            }
        }

        return null;
    }

    /**
     * Tolerant lookup: the canonical value, the Alexa name or a camel case name all resolve.
     */
    public static function resolve(string $name): ?self
    {
        return self::tryFrom($name) ?? self::tryFrom(Str::snake(preg_replace('/Intent$/', '', $name) ?? $name)) ?? self::fromAlexaName($name);
    }

    /**
     * @return list<self>
     */
    public static function configurable(): array
    {
        return array_values(array_filter(self::cases(), static fn (self $intent): bool => $intent->category() !== VoiceIntentCategory::Security));
    }
}
