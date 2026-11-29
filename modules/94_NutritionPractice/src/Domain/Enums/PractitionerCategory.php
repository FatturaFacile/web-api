<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Professional category of the practitioner; it decides the social security fund and the regulatory profile.
 */
enum PractitionerCategory: string
{
    use HasValues;

    case BIOLOGIST_NUTRITIONIST = 'biologist_nutritionist';
    case DIETITIAN = 'dietitian';
    case MEDICAL_DIETOLOGIST = 'medical_dietologist';
}
