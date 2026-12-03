<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;

/**
 * How one task capability of a company is routed: primary and fallback provider and model, endpoint, API key, data residency, PII
 * scrubbing and monthly budget. The key is encrypted at rest, hidden from serialisation and kept out of the audit ledger.
 *
 * @property TaskCapability $task_capability
 * @property AiProvider $primary_provider
 * @property AiProvider|null $fallback_provider
 * @property string $model_identifier
 * @property string|null $fallback_model_identifier
 * @property string|null $endpoint_base_url
 * @property string|null $encrypted_api_key
 * @property string|null $fallback_endpoint_base_url
 * @property string|null $fallback_encrypted_api_key
 * @property DataResidencyMode $data_residency_mode
 * @property bool $enable_pii_scrubbing_before_cloud_call
 * @property string|null $monthly_token_budget_cap_amount
 * @property BudgetCurrency $budget_currency
 * @property bool $degrade_to_local_on_budget_exceeded
 * @property bool $is_active
 */
final class TenantAiProviderRouting extends BaseEnterpriseModel
{
    protected $table = 'tenant_ai_provider_routings';

    /** @var list<string> */
    protected $hidden = ['encrypted_api_key', 'fallback_encrypted_api_key'];

    /** @var list<string> */
    protected array $auditExclude = ['encrypted_api_key', 'fallback_encrypted_api_key'];

    protected function casts(): array
    {
        return [
            'task_capability' => TaskCapability::class,
            'primary_provider' => AiProvider::class,
            'fallback_provider' => AiProvider::class,
            'data_residency_mode' => DataResidencyMode::class,
            'budget_currency' => BudgetCurrency::class,
            'encrypted_api_key' => 'encrypted',
            'fallback_encrypted_api_key' => 'encrypted',
            'enable_pii_scrubbing_before_cloud_call' => 'boolean',
            'degrade_to_local_on_budget_exceeded' => 'boolean',
            'is_active' => 'boolean',
            'monthly_token_budget_cap_amount' => 'decimal:2',
        ];
    }

    public function hasApiKey(): bool
    {
        return $this->encrypted_api_key !== null && $this->encrypted_api_key !== '';
    }

    public function hasFallbackApiKey(): bool
    {
        return $this->fallback_encrypted_api_key !== null && $this->fallback_encrypted_api_key !== '';
    }

    /**
     * Last four characters of the key, to tell two keys apart in the console; null without a key. The key itself is never returned.
     */
    public function apiKeyLastFour(): ?string
    {
        $key = $this->encrypted_api_key;

        return $key === null || $key === '' ? null : substr($key, -4);
    }
}
