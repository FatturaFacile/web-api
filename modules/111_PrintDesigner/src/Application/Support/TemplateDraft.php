<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Support;

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Support\PageGeometry;
use Modules\PrintDesigner\Domain\Support\ZoneSpec;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;

/**
 * The content of a template as the designer sends it (saved or not): what the validator checks and the preview renders.
 */
final readonly class TemplateDraft
{
    /**
     * @param  array<string, mixed>  $layout
     * @param  list<ZoneSpec>  $zones
     */
    public function __construct(
        public string $name,
        public ?string $description,
        public DocumentType $documentType,
        public PageSize $pageSize,
        public ?float $customWidthMm,
        public ?float $customHeightMm,
        public Orientation $orientation,
        public ?string $letterheadProfileId,
        public array $layout,
        public ?string $css,
        public bool $isDefault,
        public bool $isActive,
        public ?string $changeSummary,
        public array $zones,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data): self
    {
        $zones = [];

        foreach ((array) ($data['protected_zones'] ?? []) as $zone) {
            $spec = ZoneSpec::fromArray((array) $zone);
            $zones[$spec->type->value] = $spec;
        }

        return new self(
            (string) $data['name'],
            isset($data['description']) ? (string) $data['description'] : null,
            DocumentType::from((string) $data['document_type']),
            PageSize::from((string) $data['page_size']),
            isset($data['custom_width_mm']) ? (float) $data['custom_width_mm'] : null,
            isset($data['custom_height_mm']) ? (float) $data['custom_height_mm'] : null,
            Orientation::from((string) ($data['orientation'] ?? Orientation::PORTRAIT->value)),
            isset($data['letterhead_profile_id']) ? (string) $data['letterhead_profile_id'] : null,
            (array) $data['layout_schema_json'],
            isset($data['css_print_styles']) ? (string) $data['css_print_styles'] : null,
            (bool) ($data['is_default_for_tenant'] ?? false),
            (bool) ($data['is_active'] ?? true),
            isset($data['change_summary']) ? (string) $data['change_summary'] : null,
            array_values($zones),
        );
    }

    public static function fromTemplate(PrintDocumentTemplate $template): self
    {
        $template->loadMissing('zones');

        return new self(
            $template->name,
            $template->description,
            $template->document_type,
            $template->page_size,
            $template->custom_width_mm === null ? null : (float) $template->custom_width_mm,
            $template->custom_height_mm === null ? null : (float) $template->custom_height_mm,
            $template->orientation,
            $template->letterhead_profile_id,
            $template->layout_schema_json,
            $template->css_print_styles,
            $template->is_default_for_tenant,
            $template->is_active,
            null,
            $template->zoneSpecs(),
        );
    }

    /**
     * The draft of a request that overrides the stored template with an unsaved layout.
     *
     * @param  array<string, mixed>  $overrides  `layout_schema_json`, `css_print_styles`, `page_size`, `orientation`, `custom_*`, `protected_zones`
     */
    public function withOverrides(array $overrides): self
    {
        $zones = $this->zones;

        if (isset($overrides['protected_zones'])) {
            $zones = array_map(static fn (mixed $zone): ZoneSpec => ZoneSpec::fromArray((array) $zone), (array) $overrides['protected_zones']);
        }

        return new self(
            $this->name,
            $this->description,
            isset($overrides['document_type']) ? DocumentType::from((string) $overrides['document_type']) : $this->documentType,
            isset($overrides['page_size']) ? PageSize::from((string) $overrides['page_size']) : $this->pageSize,
            array_key_exists('custom_width_mm', $overrides) ? ($overrides['custom_width_mm'] === null ? null : (float) $overrides['custom_width_mm']) : $this->customWidthMm,
            array_key_exists('custom_height_mm', $overrides) ? ($overrides['custom_height_mm'] === null ? null : (float) $overrides['custom_height_mm']) : $this->customHeightMm,
            isset($overrides['orientation']) ? Orientation::from((string) $overrides['orientation']) : $this->orientation,
            array_key_exists('letterhead_profile_id', $overrides) ? ($overrides['letterhead_profile_id'] === null ? null : (string) $overrides['letterhead_profile_id']) : $this->letterheadProfileId,
            isset($overrides['layout_schema_json']) ? (array) $overrides['layout_schema_json'] : $this->layout,
            array_key_exists('css_print_styles', $overrides) ? ($overrides['css_print_styles'] === null ? null : (string) $overrides['css_print_styles']) : $this->css,
            $this->isDefault,
            $this->isActive,
            $this->changeSummary,
            $zones,
        );
    }

    public function geometry(): PageGeometry
    {
        return PageGeometry::of($this->pageSize, $this->orientation, $this->customWidthMm, $this->customHeightMm);
    }

    public function zone(ZoneType $type): ?ZoneSpec
    {
        foreach ($this->zones as $zone) {
            if ($zone->type === $type) {
                return $zone;
            }
        }

        return null;
    }
}
