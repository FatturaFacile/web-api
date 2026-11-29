<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\DosingTarget;
use Modules\PoolWellness\Domain\Enums\StandardProfile;

/**
 * Shared validation building blocks of the pool wellness requests: references stay inside the active company, readings have plausible bounds.
 */
trait PoolRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId());
    }

    /**
     * Rules of the stateless evaluation: the pool by id or a custom volume, the normative profile, the system and the readings.
     *
     * @return array<string, array<int, mixed>>
     */
    protected function evaluationRules(): array
    {
        return array_merge([
            'installation_id' => ['nullable', 'uuid', $this->inTenant('pool_installations')],
            'volume_cubic_meters' => ['required_without:installation_id', 'nullable', 'numeric', 'gt:0', 'max:9999999'],
            'standard_profile' => ['nullable', Rule::enum(StandardProfile::class)],
            'disinfection_system' => ['nullable', Rule::enum(DisinfectionSystem::class)],
            'treatments' => ['nullable', 'array'],
            'treatments.*' => [Rule::in([DosingTarget::FLOCCULANT->value, DosingTarget::ALGAECIDE->value])],
        ], $this->readingRules());
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    protected function readingRules(string $prefix = 'readings', bool $phRequired = true, bool $optional = false): array
    {
        $first = $optional ? ['nullable', 'array'] : ['required', 'array'];

        return [
            $prefix => $first,
            $prefix.'.ph' => [$phRequired ? 'required_with:'.$prefix : 'nullable', 'numeric', 'between:0,14'],
            $prefix.'.free_chlorine_mg_l' => ['nullable', 'numeric', 'between:0,50'],
            $prefix.'.total_chlorine_mg_l' => ['nullable', 'numeric', 'between:0,50'],
            $prefix.'.cyanuric_acid_mg_l' => ['nullable', 'numeric', 'between:0,500'],
            $prefix.'.total_alkalinity_tac_mg_l' => ['nullable', 'numeric', 'between:0,1000'],
            $prefix.'.calcium_hardness_th_mg_l' => ['nullable', 'numeric', 'between:0,2000'],
            $prefix.'.redox_potential_mv' => ['nullable', 'numeric', 'between:0,1500'],
            $prefix.'.salinity_g_l' => ['nullable', 'numeric', 'between:0,50'],
            $prefix.'.tds_mg_l' => ['nullable', 'numeric', 'between:0,100000'],
            $prefix.'.water_temperature_celsius' => ['nullable', 'numeric', 'between:-5,60'],
            $prefix.'.ambient_temperature_celsius' => ['nullable', 'numeric', 'between:-40,60'],
        ];
    }
}
