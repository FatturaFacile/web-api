<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Queries;

use Modules\PrintDesigner\Application\Commands\RenderDocumentToPdfOrZplCommand;
use Modules\PrintDesigner\Application\Handlers\RenderDocumentToPdfOrZplHandler;
use Modules\PrintDesigner\Application\Rendering\RenderedOutput;
use Modules\PrintDesigner\Domain\Enums\OutputFormat;

/**
 * Live preview of a template: a real tenant document (invoice, delivery note) or the realistic localised sample dataset, optionally with an unsaved draft
 * layout, in the language of the recipient or a forced preview language.
 */
final readonly class PreviewPrintTemplateWithSampleOrRealDocumentQuery
{
    /**
     * @param  array<string, mixed>|null  $draftOverrides
     */
    public function __construct(
        public string $templateId,
        public ?string $documentId = null,
        public ?string $language = null,
        public ?OutputFormat $format = null,
        public ?array $draftOverrides = null,
    ) {}

    public function handle(RenderDocumentToPdfOrZplHandler $renderer): RenderedOutput
    {
        return $renderer->handle(new RenderDocumentToPdfOrZplCommand($this->templateId, $this->documentId, $this->language, $this->format, $this->draftOverrides, false));
    }
}
