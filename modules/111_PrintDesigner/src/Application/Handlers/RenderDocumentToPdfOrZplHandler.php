<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Handlers;

use Modules\PrintDesigner\Application\Commands\RenderDocumentToPdfOrZplCommand;
use Modules\PrintDesigner\Application\Contracts\DocumentDataResolver;
use Modules\PrintDesigner\Application\Rendering\EscPosRenderer;
use Modules\PrintDesigner\Application\Rendering\PdfRenderer;
use Modules\PrintDesigner\Application\Rendering\RenderContextFactory;
use Modules\PrintDesigner\Application\Rendering\RenderedOutput;
use Modules\PrintDesigner\Application\Rendering\ZplRenderer;
use Modules\PrintDesigner\Application\Services\RecipientLocale;
use Modules\PrintDesigner\Application\Services\TemplateValidationService;
use Modules\PrintDesigner\Application\Support\RenderDocument;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\OutputFormat;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Infrastructure\SampleDocumentFactory;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;

/**
 * Renders a template to PDF (PDF/A-3 associated XML on the courtesy copy), native ZPL II or ESC/POS. The language of the document is the recipient's.
 */
final class RenderDocumentToPdfOrZplHandler
{
    /**
     * @param  iterable<DocumentDataResolver>  $resolvers
     */
    public function __construct(
        private readonly iterable $resolvers,
        private readonly SampleDocumentFactory $samples,
        private readonly RenderContextFactory $contexts,
        private readonly TemplateValidationService $validation,
        private readonly PdfRenderer $pdf,
        private readonly ZplRenderer $zpl,
        private readonly EscPosRenderer $escPos,
    ) {}

    /**
     * @throws PrintDesignerException when the document or the payment data is missing, the format does not fit the sheet or the draft breaks a rule
     */
    public function handle(RenderDocumentToPdfOrZplCommand $command): RenderedOutput
    {
        $template = PrintDocumentTemplate::query()->with('zones')->findOrFail($command->templateId);
        $draft = TemplateDraft::fromTemplate($template);

        if ($command->draftOverrides !== null && $command->draftOverrides !== []) {
            $draft = $draft->withOverrides($command->draftOverrides);
            $this->validation->assertCompliant($draft);
        }

        $format = $command->format ?? $draft->documentType->defaultFormat();

        if ($format === OutputFormat::ESCPOS && $draft->pageSize !== PageSize::THERMAL_80MM) {
            throw PrintDesignerException::because('escpos_requires_thermal');
        }

        $language = RecipientLocale::normalise($command->languageOverride);
        $document = $this->document($command, $draft, $language);
        $this->assertPaymentData($draft, $document);
        $context = $this->contexts->make($document, $draft);
        $filename = $document->title;

        $output = match ($format) {
            OutputFormat::PDF => $this->pdf->render($draft, $context, $filename, $command->embedInvoiceXml),
            OutputFormat::ZPL => $this->zpl->render($draft, $context, $filename),
            OutputFormat::ESCPOS => $this->escPos->render($draft, $context, $filename),
        };

        return $output->withFormats($context->formatter->samples($document->currency));
    }

    private function document(RenderDocumentToPdfOrZplCommand $command, TemplateDraft $draft, ?string $language): RenderDocument
    {
        $brand = $this->brand($draft);

        if ($command->documentId === null) {
            return $this->samples->make($draft->documentType, $language ?? 'it', $brand);
        }

        foreach ($this->resolvers as $resolver) {
            if ($resolver->supports($draft->documentType)) {
                $withXml = $command->embedInvoiceXml && $draft->zone(ZoneType::ITALIAN_COURTESY_FOOTER) !== null;
                $document = $resolver->resolve($command->documentId, $brand, $withXml);

                return $language === null ? $document : $document->withLanguage($language);
            }
        }

        throw PrintDesignerException::because('document_type_without_source', ['document_type' => $draft->documentType->value]);
    }

    private function brand(TemplateDraft $draft): ?TenantLetterheadProfile
    {
        if ($draft->letterheadProfileId !== null) {
            return TenantLetterheadProfile::query()->find($draft->letterheadProfileId);
        }

        return TenantLetterheadProfile::query()->where('is_default', true)->first();
    }

    /** A template with the Swiss payment part needs the validated QR-bill data of the document. */
    private function assertPaymentData(TemplateDraft $draft, RenderDocument $document): void
    {
        if ($draft->zone(ZoneType::SWISS_QR_BILL) === null || $document->qrBill !== null) {
            return;
        }

        throw PrintDesignerException::because(
            in_array($document->currency, ['CHF', 'EUR'], true) ? 'qr_bill_data_unavailable' : 'qr_bill_currency_invalid',
            ['currency' => $document->currency],
        );
    }
}
