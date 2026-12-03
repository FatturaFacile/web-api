<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Queries;

use Modules\PrintDesigner\Application\Services\BindingFieldTree;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\TemplateDataBindingField;

/**
 * A template with its protected zones, its version history and the tree of binding fields available to its document type.
 */
final readonly class GetPrintTemplateDetailQuery
{
    public function __construct(public string $templateId) {}

    /**
     * @return array{template: PrintDocumentTemplate, binding_fields: list<array{key: string, translation_key: string, children: list<TemplateDataBindingField>}>}
     */
    public function handle(BindingFieldTree $tree): array
    {
        $template = PrintDocumentTemplate::query()->with(['zones', 'versions'])->findOrFail($this->templateId);

        return ['template' => $template, 'binding_fields' => $tree->forDocumentType($template->document_type)];
    }
}
