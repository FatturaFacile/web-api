<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;

/**
 * Deterministic description of a seeded demo: the country, the chart of accounts, the size of the catalogue, the months of history, the localized
 * titles and descriptions of the launcher and the persona definitions of the switcher. Shared reference data written by the seeders. The template tenant
 * is the pre-built snapshot every provisioning clones, so a demo opens in seconds instead of seeding twelve months of history on the spot.
 *
 * persona_definitions: list of {code, role, icon, labels: {it,de,fr,en}, descriptions: {it,de,fr,en}}.
 * company_profile: legal and display data of the demo company (name, legal_name, city, branch, vat or uid number, fiscal currency, ...).
 * holding_members: for the dual-country holding, the blueprint codes of the parent and of the subsidiary.
 *
 * @property string $id
 * @property string $code
 * @property EnvironmentType $environment_type
 * @property string $country_code
 * @property string $default_locale
 * @property string $chart_of_accounts_template
 * @property int $sample_catalog_count
 * @property int $historical_months_to_generate
 * @property array<string, string> $localized_titles
 * @property array<string, string> $localized_descriptions
 * @property list<array<string, mixed>> $persona_definitions
 * @property array<string, mixed> $company_profile
 * @property array{parent: string, subsidiary: string}|null $holding_members
 * @property bool $is_active
 * @property int $sort_order
 * @property string|null $template_tenant_id
 * @property Carbon|null $template_built_at
 * @property int|null $template_build_ms
 * @property array<string, mixed>|null $template_report
 */
final class DemoSeedBlueprint extends Model
{
    use HasUuidV7;

    protected $table = 'demo_seed_blueprints';

    protected $guarded = ['id', 'created_at', 'updated_at'];

    protected function casts(): array
    {
        return [
            'environment_type' => EnvironmentType::class,
            'localized_titles' => 'array',
            'localized_descriptions' => 'array',
            'persona_definitions' => 'array',
            'company_profile' => 'array',
            'holding_members' => 'array',
            'is_active' => 'boolean',
            'template_built_at' => 'datetime',
            'template_report' => 'array',
            'sample_catalog_count' => 'integer',
            'historical_months_to_generate' => 'integer',
            'sort_order' => 'integer',
            'template_build_ms' => 'integer',
        ];
    }

    public function isHolding(): bool
    {
        return $this->environment_type === EnvironmentType::DualHoldingDemoChIt;
    }

    public function hasTemplate(): bool
    {
        return $this->template_tenant_id !== null && $this->template_built_at !== null;
    }

    public function title(string $locale): string
    {
        return $this->localized((array) $this->localized_titles, $locale);
    }

    public function description(string $locale): string
    {
        return $this->localized((array) $this->localized_descriptions, $locale);
    }

    /**
     * @param  array<string, mixed>  $values
     */
    public function localized(array $values, string $locale): string
    {
        $short = strtolower(substr($locale, 0, 2));

        return (string) ($values[$short] ?? $values['en'] ?? reset($values) ?: '');
    }
}
