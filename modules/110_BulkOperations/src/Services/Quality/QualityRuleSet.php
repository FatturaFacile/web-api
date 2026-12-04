<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Quality;

use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Models\BulkDataQualityRule;

/**
 * The effective data quality rules of a tenant for one entity: catalog defaults overlaid with the tenant's saved rules.
 */
final class QualityRuleSet
{
    /**
     * @param  array<string, array{enabled: bool, severity: string, config: array<string, mixed>|null}>  $rules  keyed by "type:code"
     */
    private function __construct(private readonly array $rules) {}

    public static function forEntity(BulkEntityDefinition $entity): self
    {
        $rules = [];

        foreach (QualityCatalog::normalizersFor($entity) as $code) {
            $rules[QualityCatalog::Normalization.':'.$code] = ['enabled' => true, 'severity' => 'info', 'config' => null];
        }

        foreach (QualityCatalog::integrityFor($entity) as $code) {
            $rules[QualityCatalog::Integrity.':'.$code] = ['enabled' => true, 'severity' => QualityCatalog::IntegrityChecks[$code] ?? 'warning', 'config' => null];
        }

        foreach (QualityCatalog::dedupeRulesFor($entity) as $code) {
            $rules[QualityCatalog::Deduplication.':'.$code] = ['enabled' => true, 'severity' => 'info', 'config' => null];
        }

        $saved = BulkDataQualityRule::query()->where('entity_type', $entity->key)->get();

        foreach ($saved as $rule) {
            $key = $rule->rule_type.':'.$rule->rule_code;

            if (isset($rules[$key])) {
                $rules[$key] = ['enabled' => $rule->is_enabled, 'severity' => $rule->severity, 'config' => $rule->config];
            }
        }

        return new self($rules);
    }

    public function isEnabled(string $type, string $code): bool
    {
        return $this->rules[$type.':'.$code]['enabled'] ?? false;
    }

    /**
     * @return 'error'|'warning'|'info'
     */
    public function severity(string $code): string
    {
        $severity = $this->rules[QualityCatalog::Integrity.':'.$code]['severity'] ?? 'warning';

        return in_array($severity, ['error', 'warning', 'info'], true) ? $severity : 'warning';
    }

    /**
     * Normalizer codes enabled for the tenant.
     *
     * @return list<string>
     */
    public function enabledNormalizers(): array
    {
        $codes = [];

        foreach ($this->rules as $key => $rule) {
            if ($rule['enabled'] && str_starts_with($key, QualityCatalog::Normalization.':')) {
                $codes[] = substr($key, strlen(QualityCatalog::Normalization) + 1);
            }
        }

        return $codes;
    }

    /**
     * @return array<string, array{enabled: bool, severity: string, config: array<string, mixed>|null}>
     */
    public function all(): array
    {
        return $this->rules;
    }
}
