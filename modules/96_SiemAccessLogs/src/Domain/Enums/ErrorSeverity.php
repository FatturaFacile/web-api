<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Enums;

/** Severity of a technical error. */
enum ErrorSeverity: string
{
    case Warning = 'Warning';
    case Error = 'Error';
    case Critical = 'Critical';
}
