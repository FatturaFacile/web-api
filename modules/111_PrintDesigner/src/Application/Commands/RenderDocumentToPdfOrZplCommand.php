<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Commands;

use Modules\PrintDesigner\Domain\Enums\OutputFormat;

/**
 * Renders a template against a real tenant document (or the localised sample dataset) to PDF, ZPL II or ESC/POS. The language is the one of the recipient
 * unless a preview language is forced; it never depends on the language of the operator.
 */
final readonly class RenderDocumentToPdfOrZplCommand
{
    /**
     * @param  array<string, mixed>|null  $draftOverrides  an unsaved layout (`layout_schema_json`, `css_print_styles`, sheet, zones) rendered instead of the stored one
     */
    public function __construct(
        public string $templateId,
        public ?string $documentId = null,
        public ?string $languageOverride = null,
        public ?OutputFormat $format = null,
        public ?array $draftOverrides = null,
        public bool $embedInvoiceXml = true,
    ) {}
}
