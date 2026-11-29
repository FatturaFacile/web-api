<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\RoundingRule;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;

/**
 * StatisticalAccountMappingRule: how one questionnaire field is extracted from the operational data. Rows without a tenant are the read-only system
 * defaults (Swiss KMU chart of accounts and Italian chart of accounts); a tenant rule for the same field overrides the default.
 *
 * @property Authority $authority
 * @property SurveyCode $survey_code
 * @property string $section_code
 * @property string $field_code
 * @property SourceDomain $source_domain
 * @property array<string, mixed>|null $source_filter_criteria
 * @property AggregationMethod $aggregation_method
 * @property RoundingRule $rounding_rule
 * @property int $sign_multiplier
 * @property bool $is_system_default
 */
final class MappingRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'stat_account_mapping_rules';

    protected function casts(): array
    {
        return [
            'authority' => Authority::class,
            'survey_code' => SurveyCode::class,
            'source_domain' => SourceDomain::class,
            'aggregation_method' => AggregationMethod::class,
            'rounding_rule' => RoundingRule::class,
            'source_filter_criteria' => 'array',
            'sign_multiplier' => 'integer',
            'is_system_default' => 'boolean',
        ];
    }
}
