<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Facades\Lang;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Support\PageGeometry;
use Modules\PrintDesigner\Domain\Support\ZoneSpec;

/**
 * A print template: the millimetre layout schema of a printed document with its print styles. Every save adds an immutable version.
 *
 * @property string|null $letterhead_profile_id
 * @property string $name
 * @property string|null $description
 * @property DocumentType $document_type
 * @property PageSize $page_size
 * @property string|null $custom_width_mm
 * @property string|null $custom_height_mm
 * @property Orientation $orientation
 * @property array<string, mixed> $layout_schema_json
 * @property string|null $css_print_styles
 * @property bool $is_default_for_tenant
 * @property bool $is_system
 * @property string|null $system_key
 * @property int $version_number
 * @property bool $is_active
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property CarbonInterface|null $updated_at
 */
final class PrintDocumentTemplate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'print_document_templates';

    protected function casts(): array
    {
        return [
            'document_type' => DocumentType::class,
            'page_size' => PageSize::class,
            'orientation' => Orientation::class,
            'layout_schema_json' => 'array',
            'custom_width_mm' => 'decimal:2',
            'custom_height_mm' => 'decimal:2',
            'is_default_for_tenant' => 'boolean',
            'is_system' => 'boolean',
            'is_active' => 'boolean',
            'version_number' => 'integer',
        ];
    }

    /** @return BelongsTo<TenantLetterheadProfile, $this> */
    public function letterhead(): BelongsTo
    {
        return $this->belongsTo(TenantLetterheadProfile::class, 'letterhead_profile_id');
    }

    /** @return HasMany<PrintDocumentTemplateVersion, $this> */
    public function versions(): HasMany
    {
        return $this->hasMany(PrintDocumentTemplateVersion::class, 'template_id')->orderByDesc('version_number');
    }

    /** @return HasMany<ProtectedRegulatoryZone, $this> */
    public function zones(): HasMany
    {
        return $this->hasMany(ProtectedRegulatoryZone::class, 'template_id');
    }

    /** The name the operator reads: system templates are translated, the templates of a tenant keep their own name. */
    public function displayName(): string
    {
        return $this->system_key === null ? $this->name : $this->systemText('name', $this->name);
    }

    public function displayDescription(): ?string
    {
        return $this->system_key === null ? $this->description : $this->systemText('description', (string) $this->description);
    }

    private function systemText(string $part, string $fallback): string
    {
        $key = 'print_designer.system_templates.'.$this->system_key.'.'.$part;

        return Lang::has($key) ? (string) __($key) : $fallback;
    }

    public function geometry(): PageGeometry
    {
        return PageGeometry::of(
            $this->page_size,
            $this->orientation,
            $this->custom_width_mm === null ? null : (float) $this->custom_width_mm,
            $this->custom_height_mm === null ? null : (float) $this->custom_height_mm,
        );
    }

    /**
     * The protected zones of the template as value objects.
     *
     * @return list<ZoneSpec>
     */
    public function zoneSpecs(): array
    {
        return $this->zones->map(static fn (ProtectedRegulatoryZone $zone): ZoneSpec => $zone->toSpec())->values()->all();
    }
}
