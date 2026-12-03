<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Domain\Support;

use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * The slots of every intent: their canonical name, the Alexa slot type and whether the intent can run without them. The sample utterances, titles and
 * descriptions are not here: they are localised texts of the database (kind utterance / prompt).
 */
final class VoiceIntentSlots
{
    public const string TYPE_TEXT = 'AMAZON.SearchQuery';

    public const string TYPE_NUMBER = 'AMAZON.NUMBER';

    public const string TYPE_DATE = 'AMAZON.DATE';

    public const string TYPE_ACTION = 'ATTENDANCE_ACTION';

    public const string TYPE_PICK_MODE = 'PICK_MODE';

    /**
     * @return list<array{name: string, type: string, required: bool}>
     */
    public static function for(VoiceIntent $intent): array
    {
        return match ($intent) {
            VoiceIntent::ClockInOutAttendance => [self::slot('action', self::TYPE_ACTION)],
            VoiceIntent::StartJobOrderTimer => [self::slot('job', self::TYPE_TEXT, true)],
            VoiceIntent::LogJobOrderHours => [self::slot('hours', self::TYPE_NUMBER, true), self::slot('job', self::TYPE_TEXT, true), self::slot('date', self::TYPE_DATE)],
            VoiceIntent::CreateCrmVisitNote => [self::slot('customer', self::TYPE_TEXT, true), self::slot('note', self::TYPE_TEXT, true), self::slot('follow_up_date', self::TYPE_DATE)],
            VoiceIntent::CreateFieldServiceReportNote => [self::slot('ticket', self::TYPE_TEXT, true), self::slot('note', self::TYPE_TEXT, true)],
            VoiceIntent::CheckItemStockAvailability => [self::slot('item', self::TYPE_TEXT, true)],
            VoiceIntent::GetNextPickByVoiceTask => [self::slot('mode', self::TYPE_PICK_MODE)],
            VoiceIntent::ConfirmPickByVoiceTask => [self::slot('check_digit', self::TYPE_NUMBER), self::slot('quantity', self::TYPE_NUMBER), self::slot('item_suffix', self::TYPE_TEXT)],
            VoiceIntent::VerifySpokenSecurityPin => [self::slot('pin', self::TYPE_NUMBER, true)],
            default => [],
        };
    }

    /**
     * @return array{name: string, type: string, required: bool}
     */
    private static function slot(string $name, string $type, bool $required = false): array
    {
        return ['name' => $name, 'type' => $type, 'required' => $required];
    }
}
