<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Services\BindingCatalog;
use Modules\PrintDesigner\Domain\Services\SystemTemplateCatalog;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\PrintDocumentTemplateVersion;
use Modules\PrintDesigner\Models\ProtectedRegulatoryZone;
use Modules\PrintDesigner\Models\TemplateDataBindingField;

/**
 * Global data of the print designer (Mod 142): the standard data-binding fields of every document type and the system templates (Swiss QR-bill invoice,
 * Italian courtesy invoice, quote, DDT, dunning letter, payslip, 100 x 150 mm ZPL label, funeral poster). The rows have no company (readable by all, writable by
 * none) and are replaced by their key, so the seeder is idempotent. The texts come from the seeded dictionary (PRINTD.*) and lang/print_designer.php.
 */
final class SystemPrintTemplatesSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $this->bindingFields();

        foreach (SystemTemplateCatalog::all() as $definition) {
            $template = PrintDocumentTemplate::query()->updateOrCreate(
                ['tenant_id' => null, 'system_key' => $definition['key']],
                [
                    'letterhead_profile_id' => null,
                    'name' => $definition['key'],
                    'description' => null,
                    'document_type' => $definition['document_type'],
                    'page_size' => $definition['page_size'],
                    'custom_width_mm' => $definition['custom_width_mm'],
                    'custom_height_mm' => $definition['custom_height_mm'],
                    'orientation' => $definition['orientation'],
                    'layout_schema_json' => $definition['layout'],
                    'css_print_styles' => null,
                    'is_default_for_tenant' => $definition['default'],
                    'is_system' => true,
                    'is_active' => true,
                ],
            );

            $zones = [];

            foreach ($definition['zones'] as $zone) {
                $zones[] = ProtectedRegulatoryZone::query()->updateOrCreate(
                    ['tenant_id' => null, 'template_id' => $template->getKey(), 'zone_type' => $zone->value],
                    [
                        'locked_dimensions_mm' => $zone->lockedDimensionsMm(),
                        'enforced_font_family' => $zone->defaultFont(),
                        'perforation_scissors_line_enabled' => true,
                        'is_locked' => true,
                    ],
                );
            }

            PrintDocumentTemplateVersion::query()->updateOrCreate(
                ['tenant_id' => null, 'template_id' => $template->getKey(), 'version_number' => 1],
                [
                    'layout_schema_json' => $definition['layout'],
                    'css_print_styles' => null,
                    'protected_zones_snapshot_json' => array_map(static fn (ProtectedRegulatoryZone $zone): array => [
                        'zone_type' => $zone->zone_type->value, 'enforced_font_family' => $zone->enforced_font_family,
                        'perforation_scissors_line_enabled' => $zone->perforation_scissors_line_enabled, 'is_locked' => $zone->is_locked,
                    ], $zones),
                    'geometry_snapshot_json' => [
                        'document_type' => $definition['document_type']->value, 'page_size' => $definition['page_size']->value, 'orientation' => $definition['orientation']->value,
                        'custom_width_mm' => $definition['custom_width_mm'], 'custom_height_mm' => $definition['custom_height_mm'],
                    ],
                    'change_summary' => 'System template',
                ],
            );
        }
    }

    /**
     * One row per path and document type (`*` for the paths that apply to every type).
     */
    private function bindingFields(): void
    {
        foreach (BindingCatalog::definitions() as $definition) {
            $types = $definition['documents'] === '*' ? ['*'] : (array) $definition['documents'];

            foreach ($types as $type) {
                TemplateDataBindingField::query()->updateOrCreate(
                    ['tenant_id' => null, 'document_type' => $type, 'field_path' => '{{'.$definition['path'].'}}'],
                    [
                        'category' => $definition['category'],
                        'translation_key' => BindingCatalog::translationKey($definition['path']),
                        'data_type' => $definition['data_type'],
                        'calculation_formula' => null,
                        'conditional_visibility_expression' => null,
                        'localized_format_rule' => null,
                        'is_system' => true,
                    ],
                );
            }
        }

        // Types that no longer exist in the catalogue must not linger.
        TemplateDataBindingField::query()->whereNull('tenant_id')->where('document_type', '!=', '*')->whereNotIn('document_type', DocumentType::values())->forceDelete();
    }
}
