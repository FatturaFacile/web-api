<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * Region where a model processes the data.
 */
enum RegionCode: string
{
    use HasValues;

    case CH = 'CH';
    case EU = 'EU';
    case US = 'US';

    /** The value of the tenant policy list that opens the region: CH and EU by name, US only with GLOBAL. */
    public function policyKey(): string
    {
        return $this === self::US ? 'GLOBAL' : $this->value;
    }
}
