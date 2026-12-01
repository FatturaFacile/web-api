<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\DangerousGoods\Domain\Enums\LoadingRuleSource;
use Modules\DangerousGoods\Domain\Enums\MixedLoadingRule;

/**
 * Compatibility of two hazard classes in the same transport unit or storage location: allowed, prohibited or conditional on a segregation.
 *
 * @property string $class_a
 * @property string $class_b
 * @property MixedLoadingRule $rule
 * @property string $reason_code
 * @property LoadingRuleSource $source
 */
final class AdrMixedLoadingRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'adr_mixed_loading_rules';

    protected function casts(): array
    {
        return [
            'rule' => MixedLoadingRule::class,
            'source' => LoadingRuleSource::class,
        ];
    }
}
