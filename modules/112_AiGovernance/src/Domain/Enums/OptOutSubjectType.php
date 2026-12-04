<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * Who objects to the AI processing: a user of the company or a person of the registry.
 */
enum OptOutSubjectType: string
{
    use HasValues;

    case USER = 'user';
    case CUSTOMER = 'customer';
    case SUPPLIER = 'supplier';
    case EMPLOYEE = 'employee';
}
