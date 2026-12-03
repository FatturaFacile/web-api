<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\PrintDocumentTemplateVersion;
use Modules\PrintDesigner\Models\ProtectedRegulatoryZone;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;

/**
 * Persists a validated template: the row, its protected zones, the atomic switch of the default template of a document type and the immutable
 * version snapshot of every save. Every write runs in one transaction.
 */
final class PrintTemplateWriter
{
    /**
     * Creates a template (version 1) or applies the draft to an existing one (next version).
     */
    public function persist(?PrintDocumentTemplate $template, TemplateDraft $draft, ?string $userId, ?string $summary = null): PrintDocumentTemplate
    {
        if ($draft->letterheadProfileId !== null && ! TenantLetterheadProfile::query()->whereKey($draft->letterheadProfileId)->exists()) {
            throw PrintDesignerException::because('letterhead_not_found', [], 404);
        }

        return DB::transaction(function () use ($template, $draft, $userId, $summary): PrintDocumentTemplate {
            $attributes = [
                'letterhead_profile_id' => $draft->letterheadProfileId,
                'name' => $draft->name,
                'description' => $draft->description,
                'document_type' => $draft->documentType,
                'page_size' => $draft->pageSize,
                'custom_width_mm' => $draft->customWidthMm,
                'custom_height_mm' => $draft->customHeightMm,
                'orientation' => $draft->orientation,
                'layout_schema_json' => $draft->layout,
                'css_print_styles' => $draft->css,
                'is_active' => $draft->isActive,
                'updated_by' => $userId,
            ];

            if ($template === null) {
                $template = PrintDocumentTemplate::query()->create($attributes + ['version_number' => 1, 'is_default_for_tenant' => false, 'is_system' => false, 'created_by' => $userId]);
            } else {
                $locked = PrintDocumentTemplate::query()->lockForUpdate()->findOrFail($template->getKey());
                $locked->update($attributes + ['version_number' => $locked->version_number + 1]);
                $template = $locked;
            }

            $this->syncZones($template, $draft, $userId);

            if ($draft->isDefault) {
                $this->makeDefault($template);
            }

            $this->snapshot($template->refresh(), $summary ?? $draft->changeSummary, $userId);

            return $template->load(['zones', 'versions']);
        });
    }

    /**
     * Only one template per tenant and document type is the default: the switch is atomic.
     */
    public function makeDefault(PrintDocumentTemplate $template): void
    {
        DB::transaction(function () use ($template): void {
            PrintDocumentTemplate::query()
                ->where('document_type', $template->document_type->value)
                ->whereKeyNot($template->getKey())
                ->where('is_default_for_tenant', true)
                ->update(['is_default_for_tenant' => false]);

            $template->forceFill(['is_default_for_tenant' => true])->save();
        });
    }

    /**
     * Stores the immutable snapshot of the current state of the template.
     */
    public function snapshot(PrintDocumentTemplate $template, ?string $summary, ?string $userId): PrintDocumentTemplateVersion
    {
        $template->load('zones');

        return PrintDocumentTemplateVersion::query()->create([
            'template_id' => $template->getKey(),
            'version_number' => $template->version_number,
            'layout_schema_json' => $template->layout_schema_json,
            'css_print_styles' => $template->css_print_styles,
            'protected_zones_snapshot_json' => $template->zones->map(static fn (ProtectedRegulatoryZone $zone): array => [
                'zone_type' => $zone->zone_type->value,
                'enforced_font_family' => $zone->enforced_font_family,
                'perforation_scissors_line_enabled' => $zone->perforation_scissors_line_enabled,
                'is_locked' => $zone->is_locked,
            ])->values()->all(),
            'geometry_snapshot_json' => [
                'document_type' => $template->document_type->value,
                'page_size' => $template->page_size->value,
                'orientation' => $template->orientation->value,
                'custom_width_mm' => $template->custom_width_mm,
                'custom_height_mm' => $template->custom_height_mm,
            ],
            'change_summary' => $summary === null ? null : mb_substr($summary, 0, 255),
            'created_by' => $userId,
        ]);
    }

    private function syncZones(PrintDocumentTemplate $template, TemplateDraft $draft, ?string $userId): void
    {
        $wanted = [];

        foreach ($draft->zones as $zone) {
            $wanted[] = $zone->type->value;
            ProtectedRegulatoryZone::query()->updateOrCreate(
                ['template_id' => $template->getKey(), 'zone_type' => $zone->type->value],
                [
                    'locked_dimensions_mm' => $zone->dimensions(),
                    'enforced_font_family' => $zone->enforcedFont,
                    'perforation_scissors_line_enabled' => $zone->perforationScissorsLine,
                    'is_locked' => $zone->locked,
                    'updated_by' => $userId,
                ],
            );
        }

        ProtectedRegulatoryZone::query()
            ->where('template_id', $template->getKey())
            ->whereNotIn('zone_type', $wanted === [] ? [''] : $wanted)
            ->get()
            ->each(static fn (ProtectedRegulatoryZone $zone): ?bool => $zone->forceDelete());
    }
}
