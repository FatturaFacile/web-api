<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Modules\IndustrialIot\Domain\Enums\OperatorReasonCode;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;

/**
 * Shared validation rules of the IoT requests.
 */
trait IotRules
{
    /**
     * @return array<string, list<mixed>>
     */
    protected function mappingRules(): array
    {
        $rules = ['node_mappings' => ['required', 'array']];

        foreach (NodeMappingValidator::KEYS as $key) {
            $rules['node_mappings.'.$key] = ['nullable', 'string', 'max:200'];
        }

        return $rules;
    }

    protected function protocolRule(): array
    {
        return ['required', Rule::in(ProtocolType::values())];
    }

    /**
     * Rule of a uuid that must exist in the table inside the active company.
     */
    protected function tenantExists(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
    }

    /**
     * @return list<mixed>
     */
    protected function reasonRule(): array
    {
        return ['required', Rule::in(OperatorReasonCode::values())];
    }
}
