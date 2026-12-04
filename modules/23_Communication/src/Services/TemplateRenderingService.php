<?php

declare(strict_types=1);

namespace Modules\Communication\Services;

use App\Services\Pdf\RenderedPdf;
use Modules\Communication\Models\CommunicationTemplate;

/**
 * Renders a template, saved or still being typed, for the live preview and the letter PDF. The variables come, in
 * increasing priority, from sample values (no document chosen), from the invoice or quote chosen, and from the ones the
 * caller sends explicitly.
 */
final readonly class TemplateRenderingService
{
    public function __construct(
        private TemplateRenderer $renderer,
        private DocumentPlaceholderResolver $placeholders,
        private LetterPdfService $letters,
    ) {}

    /**
     * @param  array{template_id?: ?string, subject?: ?string, body?: ?string, document_type?: ?string, document_id?: ?string, variables?: ?array<string, scalar|null>}  $input
     * @return array{subject: ?string, body: string, placeholders: list<string>, unresolved: list<string>, uses_sample_data: bool, variables: array<string, string>}
     */
    public function preview(array $input): array
    {
        [$subject, $body] = $this->texts($input);
        $usesSample = empty($input['document_id']);
        $variables = $usesSample
            ? $this->placeholders->samples()
            : $this->placeholders->forDocument((string) $input['document_type'], (string) $input['document_id']);
        $variables = [...$variables, ...array_map('strval', array_filter($input['variables'] ?? [], static fn (mixed $v): bool => $v !== null))];

        return [...$this->renderer->renderLenient($subject, $body, $variables), 'uses_sample_data' => $usesSample, 'variables' => $variables];
    }

    /**
     * @param  array{template_id?: ?string, subject?: ?string, body?: ?string, document_type?: ?string, document_id?: ?string, variables?: ?array<string, scalar|null>}  $input
     */
    public function letter(array $input): RenderedPdf
    {
        $rendered = $this->preview($input);

        return $this->letters->render($rendered['subject'], $rendered['body'], $rendered['variables']['client_name'] ?? null);
    }

    /**
     * @param  array{template_id?: ?string, subject?: ?string, body?: ?string}  $input
     * @return array{0: ?string, 1: string}
     */
    private function texts(array $input): array
    {
        if (! empty($input['template_id'])) {
            $template = CommunicationTemplate::query()->findOrFail($input['template_id']);

            return [$input['subject'] ?? $template->subject, $input['body'] ?? $template->body];
        }

        return [$input['subject'] ?? null, (string) ($input['body'] ?? '')];
    }
}
