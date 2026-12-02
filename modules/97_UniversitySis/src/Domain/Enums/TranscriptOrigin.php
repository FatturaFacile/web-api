<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Origin of an entry of the electronic booklet.
 */
enum TranscriptOrigin: string
{
    use HasValues;

    private const string LABEL_GROUP = 'TRANSCRIPT_ORIGIN';

    case ExamMinutes = 'exam_minutes';
    case TransferValidation = 'transfer_validation';
    case ErasmusSempRecognition = 'erasmus_semp_recognition';
}
