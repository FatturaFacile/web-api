<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Enums;

use Modules\IndustrialIot\Domain\Enums\Concerns\HasValues;

/**
 * Reason codes an operator assigns to a stop with one click.
 */
enum OperatorReasonCode: string
{
    use HasValues;

    case MATERIAL_SHORTAGE = 'MATERIAL_SHORTAGE';
    case TOOL_CHANGE = 'TOOL_CHANGE';
    case OPERATOR_ABSENT = 'OPERATOR_ABSENT';
    case MECHANICAL_FAILURE = 'MECHANICAL_FAILURE';
    case ELECTRICAL_FAILURE = 'ELECTRICAL_FAILURE';
    case QUALITY_ISSUE = 'QUALITY_ISSUE';
    case NO_ORDER = 'NO_ORDER';
    case CLEANING = 'CLEANING';
    case OTHER = 'OTHER';
}
