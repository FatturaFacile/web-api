<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Enums;

/** Outcome of the verification of a hash chain. */
enum ChainStatus: string
{
    case Valid = 'valid';
    case Broken = 'broken';
    case Empty = 'empty';
}
