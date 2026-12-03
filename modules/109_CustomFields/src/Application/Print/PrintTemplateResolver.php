<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use Illuminate\Database\Eloquent\Model;
use Modules\CustomFields\Models\PrintTemplate;

/**
 * Chooses the template of a document. A template saved on the document (`print_template_id`) always wins. Otherwise the active templates of the document
 * type are scored: a brand match (+4), a product line match (+2) and a language match (+1) beat the plain default (+0.5), a template of another language,
 * brand or product line is excluded, and a template of the company wins over a system template of the same score. The standard document PDFs only switch
 * to the template engine when the company owns the template (explicit choice or its own default), so the legacy layout stays until a company opts in.
 */
final class PrintTemplateResolver
{
    public function forDocument(Model $document, string $documentType, ?string $language): ?PrintTemplate
    {
        $explicit = $document->getAttribute('print_template_id');

        if (is_string($explicit) && $explicit !== '') {
            $template = PrintTemplate::query()->where('is_active', true)->where('document_type', $documentType)->find($explicit);

            if ($template !== null) {
                return $template;
            }
        }

        return $this->resolve(
            $documentType,
            $language,
            is_string($document->getAttribute('brand')) ? $document->getAttribute('brand') : null,
            is_string($document->getAttribute('product_line')) ? $document->getAttribute('product_line') : null,
            false,
        );
    }

    public function resolve(string $documentType, ?string $language, ?string $brand = null, ?string $productLine = null, bool $includeSystem = true): ?PrintTemplate
    {
        $best = null;
        $bestScore = -1.0;

        $candidates = PrintTemplate::query()
            ->where('document_type', $documentType)
            ->where('is_active', true)
            ->when(! $includeSystem, static fn ($query) => $query->where('is_system', false))
            ->get();

        foreach ($candidates as $candidate) {
            $score = $this->score($candidate, $language, $brand, $productLine);

            if ($score !== null && $score > $bestScore) {
                $best = $candidate;
                $bestScore = $score;
            }
        }

        return $best;
    }

    private function score(PrintTemplate $template, ?string $language, ?string $brand, ?string $productLine): ?float
    {
        $score = 0.0;

        foreach ([['brand', $brand, 4.0], ['product_line', $productLine, 2.0], ['language', $language === null ? null : strtolower(substr($language, 0, 2)), 1.0]] as [$field, $wanted, $weight]) {
            $own = $template->{$field};

            if ($own === null || $own === '') {
                continue;
            }

            if ($wanted === null || strcasecmp((string) $own, (string) $wanted) !== 0) {
                return null;
            }

            $score += $weight;
        }

        if ($template->is_default) {
            $score += 0.5;
        } elseif ($score === 0.0) {
            // A template with no distinguishing trait that is not the default only applies when picked explicitly.
            return null;
        }

        return $score + ($template->is_system ? 0.0 : 0.25);
    }
}
