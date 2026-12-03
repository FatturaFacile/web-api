<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Services;

use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;

/**
 * Lookup, deletion, default switching and copying of templates. System templates (no tenant) are read-only: the tenant copies them to change them.
 */
final class TemplateLifecycleService
{
    public function __construct(private readonly PrintTemplateWriter $writer) {}

    public function find(string $id): PrintDocumentTemplate
    {
        return PrintDocumentTemplate::query()->with('zones')->findOrFail($id);
    }

    /**
     * @throws PrintDesignerException for a system template
     */
    public function delete(PrintDocumentTemplate $template): void
    {
        $this->assertEditable($template);
        $template->delete();
    }

    /**
     * @throws PrintDesignerException for a system template
     */
    public function setDefault(PrintDocumentTemplate $template): PrintDocumentTemplate
    {
        $this->assertEditable($template);
        $this->writer->makeDefault($template);

        return $template->refresh()->load(['zones', 'versions']);
    }

    /** The content of the template as the draft of a new copy (never the default). */
    public function copyOf(PrintDocumentTemplate $source): TemplateDraft
    {
        $draft = TemplateDraft::fromTemplate($source);

        return new TemplateDraft(
            mb_substr((string) __('print_designer.messages.copy_name', ['name' => $source->displayName()]), 0, 160), $source->displayDescription(), $draft->documentType, $draft->pageSize,
            $draft->customWidthMm, $draft->customHeightMm, $draft->orientation, $draft->letterheadProfileId, $draft->layout, $draft->css, false, $draft->isActive,
            (string) __('print_designer.messages.copy_summary', ['name' => $source->displayName()]), $draft->zones,
        );
    }

    private function assertEditable(PrintDocumentTemplate $template): void
    {
        if ($template->tenant_id === null || $template->is_system) {
            throw PrintDesignerException::because('system_template_read_only', [], 403);
        }
    }
}
