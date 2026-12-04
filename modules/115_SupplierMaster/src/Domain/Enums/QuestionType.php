<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\Enums;

enum QuestionType: string
{
    case Boolean = 'boolean';
    case SingleChoice = 'single_choice';
    case MultipleChoice = 'multiple_choice';
    case Numeric = 'numeric';
    case File = 'file';
}
