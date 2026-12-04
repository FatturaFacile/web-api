<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\RegionCode;

/**
 * Route of a data sensitivity class (and optionally of one feature) to a model provider, with an optional fallback that obeys the same sovereignty rules.
 *
 * @property DataSensitivityClass $data_sensitivity_class
 * @property FeatureCode|null $feature_module
 * @property LlmProvider $primary_provider
 * @property LlmProvider|null $fallback_provider
 * @property string $model_name
 * @property string|null $endpoint_url
 * @property RegionCode $region_code
 * @property bool $is_sovereign_local
 * @property bool $zero_data_retention
 * @property string|null $fallback_model_name
 * @property string|null $fallback_endpoint_url
 * @property RegionCode|null $fallback_region_code
 * @property bool $fallback_zero_data_retention
 * @property string|null $encrypted_api_key
 * @property int $max_tokens_per_request
 * @property string $temperature_cap
 * @property bool $is_active
 */
final class TenantLlmRoutingPolicy extends BaseEnterpriseModel
{
    protected $table = 'tenant_llm_routing_policies';

    /** @var list<string> */
    protected $hidden = ['encrypted_api_key'];

    /** @var list<string> The key is a secret: it never enters the audit trail. */
    protected array $auditExclude = ['encrypted_api_key'];

    protected function casts(): array
    {
        return [
            'data_sensitivity_class' => DataSensitivityClass::class,
            'feature_module' => FeatureCode::class,
            'primary_provider' => LlmProvider::class,
            'fallback_provider' => LlmProvider::class,
            'region_code' => RegionCode::class,
            'fallback_region_code' => RegionCode::class,
            'is_sovereign_local' => 'boolean',
            'zero_data_retention' => 'boolean',
            'fallback_zero_data_retention' => 'boolean',
            'encrypted_api_key' => 'encrypted',
            'max_tokens_per_request' => 'integer',
            'temperature_cap' => 'decimal:2',
            'is_active' => 'boolean',
        ];
    }
}
