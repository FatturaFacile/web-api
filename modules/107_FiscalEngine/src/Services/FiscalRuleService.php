<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Services;

use Illuminate\Support\Facades\DB;
use Modules\FiscalEngine\Exceptions\FiscalEngineException;
use Modules\FiscalEngine\Models\FiscalRule;
use Modules\FiscalEngine\Repositories\FiscalRuleRepository;

/**
 * Company rules of the temporal fiscal rule table: a company may add its own rows (the global statutory ones stay read-only),
 * and the periods of one country, type and code must not overlap inside the company.
 */
final class FiscalRuleService
{
    public function __construct(private readonly FiscalRuleRepository $rules) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws FiscalEngineException rule_period_overlap
     */
    public function create(array $data, ?string $userId): FiscalRule
    {
        $attributes = $this->normalize($data);
        $this->assertNoOverlap($attributes, null);

        return DB::transaction(fn (): FiscalRule => $this->rules->create($attributes + ['created_by' => $userId, 'updated_by' => $userId]));
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws FiscalEngineException rule_period_overlap
     */
    public function update(FiscalRule $rule, array $data, ?string $userId): FiscalRule
    {
        $attributes = $this->normalize($data + [
            'country' => $rule->country, 'rule_type' => $rule->rule_type, 'code' => $rule->code,
            'valid_from' => $rule->valid_from->toDateString(), 'valid_to' => $rule->valid_to?->toDateString(),
        ]);
        $this->assertNoOverlap($attributes, (string) $rule->getKey());

        return DB::transaction(fn (): FiscalRule => $this->rules->update($rule, $attributes + ['updated_by' => $userId]));
    }

    public function delete(FiscalRule $rule): void
    {
        $this->rules->delete($rule);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function normalize(array $data): array
    {
        $attributes = array_intersect_key($data, array_flip(['country', 'rule_type', 'code', 'value_decimal', 'value', 'valid_from', 'valid_to', 'is_active', 'legal_reference', 'notes']));

        if (isset($attributes['country'])) {
            $attributes['country'] = strtoupper((string) $attributes['country']);
        }

        return $attributes;
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    private function assertNoOverlap(array $attributes, ?string $ignoreId): void
    {
        if (($attributes['is_active'] ?? true) === false) {
            return;
        }

        if ($this->rules->overlaps(
            (string) $attributes['country'],
            (string) $attributes['rule_type'],
            (string) $attributes['code'],
            (string) $attributes['valid_from'],
            isset($attributes['valid_to']) ? (string) $attributes['valid_to'] : null,
            $ignoreId,
        )) {
            throw FiscalEngineException::because('rule_period_overlap', ['country' => (string) $attributes['country'], 'type' => (string) $attributes['rule_type'], 'code' => (string) $attributes['code']], 409);
        }
    }
}
