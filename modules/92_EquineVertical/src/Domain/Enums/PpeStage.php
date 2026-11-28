<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * The five stages of the standardized pre-purchase examination.
 */
enum PpeStage: string
{
    use HasValues;

    case STAGE_1_REST = 'stage_1_rest';
    case STAGE_2_MOVEMENT = 'stage_2_movement';
    case STAGE_3_FLEXION = 'stage_3_flexion';
    case STAGE_4_EXERCISE = 'stage_4_exercise';
    case STAGE_5_RADIOGRAPHY = 'stage_5_radiography';
}
