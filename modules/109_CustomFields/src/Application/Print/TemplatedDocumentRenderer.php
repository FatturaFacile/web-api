<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use Illuminate\Database\Eloquent\Model;
use Modules\CustomFields\Application\Print\Engines\PdfEngineManager;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Models\PrintTemplate;

/**
 * Renders a template (saved or the unsaved one of the designer) with document data to HTML or PDF.
 */
final class TemplatedDocumentRenderer
{
    public function __construct(
        private readonly HtmlComposer $composer,
        private readonly PdfEngineManager $engines,
        private readonly DocumentDataBuilder $data,
    ) {}

    /**
     * @param  array<string, mixed>|PrintTemplate  $template
     * @param  array<string, mixed>  $data  variables (see DocumentDataBuilder)
     */
    public function html(array|PrintTemplate $template, array $data, ?string $driver = null): string
    {
        return $this->composer->compose($this->payload($template), $data, $driver ?? $this->engines->engine()->name());
    }

    /**
     * @param  array<string, mixed>|PrintTemplate  $template
     * @param  array<string, mixed>  $data
     */
    public function pdf(array|PrintTemplate $template, array $data): string
    {
        $engine = $this->engines->engine();
        $payload = $this->payload($template);

        return $engine->render($this->composer->compose($payload, $data, $engine->name()), [
            'format' => (string) ($payload['page_format'] ?? 'A4'),
            'orientation' => ($payload['orientation'] ?? 'portrait') === 'landscape' ? 'landscape' : 'portrait',
        ]);
    }

    /**
     * @param  array<string, mixed>|PrintTemplate  $template
     */
    public function pdfForDocument(array|PrintTemplate $template, Model $document, CustomFieldEntity $entity, array $view, string $language): string
    {
        return $this->pdf($template, $this->data->fromDocument($document, $entity, $view, $language));
    }

    /**
     * @param  array<string, mixed>|PrintTemplate  $template
     * @return array<string, mixed>
     */
    private function payload(array|PrintTemplate $template): array
    {
        return $template instanceof PrintTemplate ? $template->only(['page_format', 'orientation', 'margins', 'fonts', 'palette', 'blocks', 'custom_css']) : $template;
    }
}
