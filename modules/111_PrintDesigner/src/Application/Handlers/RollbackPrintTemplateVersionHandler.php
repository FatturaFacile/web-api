<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Handlers;

use Modules\PrintDesigner\Application\Commands\RollbackPrintTemplateVersionCommand;
use Modules\PrintDesigner\Application\Services\PrintTemplateWriter;
use Modules\PrintDesigner\Application\Services\TemplateValidationService;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Domain\Support\ZoneSpec;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\PrintDocumentTemplateVersion;

final class RollbackPrintTemplateVersionHandler
{
    public function __construct(private readonly TemplateValidationService $validation, private readonly PrintTemplateWriter $writer) {}

    /**
     * The restored content is validated again (the rules may have changed since the version was saved) and stored as a **new** version: the history only grows.
     *
     * @throws PrintDesignerException when the version is unknown, the template is read-only or the restored layout is no longer compliant
     */
    public function handle(RollbackPrintTemplateVersionCommand $command): PrintDocumentTemplate
    {
        $template = PrintDocumentTemplate::query()->findOrFail($command->templateId);

        if ($template->tenant_id === null || $template->is_system) {
            throw PrintDesignerException::because('system_template_read_only', [], 403);
        }

        $version = PrintDocumentTemplateVersion::query()
            ->where('template_id', $template->getKey())
            ->where('version_number', $command->versionNumber)
            ->first();

        if ($version === null) {
            throw PrintDesignerException::because('version_not_found', ['version' => $command->versionNumber], 404);
        }

        $draft = $this->restoredDraft($template, $version);
        $this->validation->assertCompliant($draft);

        $summary = $command->changeSummary ?? __('print_designer.messages.rollback_summary', ['version' => $version->version_number]);

        return $this->writer->persist($template, $draft, $command->userId, $summary);
    }

    private function restoredDraft(PrintDocumentTemplate $template, PrintDocumentTemplateVersion $version): TemplateDraft
    {
        $current = TemplateDraft::fromTemplate($template);
        $geometry = $version->geometry_snapshot_json ?? [];
        $zones = $version->protected_zones_snapshot_json === null
            ? $current->zones
            : array_map(static fn (array $zone): ZoneSpec => ZoneSpec::fromArray($zone), $version->protected_zones_snapshot_json);

        return new TemplateDraft(
            $current->name,
            $current->description,
            isset($geometry['document_type']) ? DocumentType::from((string) $geometry['document_type']) : $current->documentType,
            isset($geometry['page_size']) ? PageSize::from((string) $geometry['page_size']) : $current->pageSize,
            isset($geometry['custom_width_mm']) ? (float) $geometry['custom_width_mm'] : null,
            isset($geometry['custom_height_mm']) ? (float) $geometry['custom_height_mm'] : null,
            isset($geometry['orientation']) ? Orientation::from((string) $geometry['orientation']) : $current->orientation,
            $current->letterheadProfileId,
            $version->layout_schema_json,
            $version->css_print_styles,
            false,
            $current->isActive,
            null,
            $zones,
        );
    }
}
