<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\PiiEntityType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;

/**
 * AI governance settings of a company: master switch, redaction mode, vault TTL, human in the loop rules, zero data retention and allowed regions.
 *
 * @property bool $is_ai_enabled
 * @property RedactionMode $default_redaction_mode
 * @property int $vault_ttl_seconds
 * @property bool $require_hitl_for_accounting
 * @property bool $require_hitl_for_tax
 * @property bool $require_hitl_for_hr
 * @property bool $zero_data_retention_enforced
 * @property list<string>|null $allowed_regions
 * @property array<string, mixed>|null $pii_entity_rules
 */
final class TenantAiPolicy extends BaseEnterpriseModel
{
    protected $table = 'tenant_ai_policies';

    protected function casts(): array
    {
        return [
            'is_ai_enabled' => 'boolean',
            'default_redaction_mode' => RedactionMode::class,
            'vault_ttl_seconds' => 'integer',
            'require_hitl_for_accounting' => 'boolean',
            'require_hitl_for_tax' => 'boolean',
            'require_hitl_for_hr' => 'boolean',
            'zero_data_retention_enforced' => 'boolean',
            'allowed_regions' => 'array',
            'pii_entity_rules' => 'array',
        ];
    }

    public function requiresHitlFor(ActionCategory $category): bool
    {
        return match ($category) {
            ActionCategory::ACCOUNTING => $this->require_hitl_for_accounting,
            ActionCategory::TAX => $this->require_hitl_for_tax,
            ActionCategory::HR => $this->require_hitl_for_hr,
            ActionCategory::NONE => false,
        };
    }

    /**
     * @return list<string>
     */
    public function allowedRegionList(): array
    {
        $regions = array_values(array_filter((array) $this->allowed_regions, 'is_string'));

        return $regions === [] ? ['CH', 'EU'] : $regions;
    }

    /**
     * PiiEntityType values the tenant switched off.
     *
     * @return list<string>
     */
    public function disabledPiiTypes(): array
    {
        $disabled = [];

        foreach (PiiEntityType::values() as $type) {
            if (($this->pii_entity_rules[$type]['enabled'] ?? true) === false) {
                $disabled[] = $type;
            }
        }

        return $disabled;
    }

    /**
     * Custom PCRE patterns of the tenant by PiiEntityType value.
     *
     * @return array<string, list<string>>
     */
    public function customPatterns(): array
    {
        $patterns = [];

        foreach (PiiEntityType::values() as $type) {
            $list = array_values(array_filter((array) ($this->pii_entity_rules[$type]['patterns'] ?? []), 'is_string'));

            if ($list !== []) {
                $patterns[$type] = $list;
            }
        }

        return $patterns;
    }
}
