<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Illuminate\Support\Facades\Lang;
use Modules\PrintDesigner\Application\Support\RenderDocument;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\FieldDataType;
use Modules\PrintDesigner\Domain\Services\BindingCatalog;
use Modules\PrintDesigner\Domain\Services\Expression\ExpressionEvaluator;
use Modules\PrintDesigner\Domain\Services\Render\LocaleFormatter;
use Modules\PrintDesigner\Models\TemplateDataBindingField;
use Throwable;

/**
 * Builds the render context of a document: the recipient formatter and captions, the calculated custom fields of the tenant (`Calc.*`) evaluated against
 * the document, and the format of every data path.
 */
final class RenderContextFactory
{
    public function __construct(private readonly ExpressionEvaluator $evaluator, private readonly QrBillSlipHtml $slip) {}

    public function make(RenderDocument $document, TemplateDraft $template): RenderContext
    {
        $formats = [];

        foreach (BindingCatalog::definitions() as $row) {
            $formats[$row['path']] = $this->format($row['data_type'], null);
        }

        $data = $document->data;

        foreach (BindingCatalog::CAPTIONS as $caption) {
            $data['Caption'][$caption] = Lang::get('print_designer.captions.'.BindingCatalog::captionLangKey($caption), [], $document->language);
        }

        foreach (TemplateDataBindingField::query()->where('is_system', false)->whereIn('document_type', ['*', $template->documentType->value])->get() as $field) {
            $path = $field->path();
            $formats[$path] = $this->format($field->data_type, $field->localized_format_rule);

            if ($field->calculation_formula !== null && str_starts_with($path, 'Calc.')) {
                $data['Calc'][substr($path, 5)] = $this->calculate($field->calculation_formula, $data);
            }
        }

        $document = new RenderDocument(
            $document->documentType, $document->language, $document->country, $document->currency, $data, $document->lines, $document->vatRows,
            $document->qrBill, $document->title, $document->embeddedXml, $document->sample,
        );

        return new RenderContext(
            $document, new LocaleFormatter($document->language, $document->country), new RenderLabels($document->language), $this->evaluator, $this->slip,
            $template->zones, $formats,
        );
    }

    /**
     * @param  array<string, mixed>|null  $rule
     * @return array<string, mixed>
     */
    private function format(FieldDataType $type, ?array $rule): array
    {
        $base = match ($type) {
            FieldDataType::CURRENCY => ['type' => 'currency'],
            FieldDataType::DATE => ['type' => 'date'],
            FieldDataType::NUMBER => ['type' => 'number'],
            FieldDataType::BOOLEAN => ['type' => 'boolean'],
            default => ['type' => 'text'],
        };

        return array_merge($base, array_intersect_key($rule ?? [], array_flip(['type', 'decimals'])));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function calculate(string $formula, array $data): mixed
    {
        try {
            return $this->evaluator->evaluate($formula, $data);
        } catch (Throwable) {
            return null;
        }
    }
}
