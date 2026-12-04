<?php

declare(strict_types=1);

namespace Modules\Communication\Services;

use App\Contracts\PdfGenerator;
use App\Models\DocumentTemplate;
use App\Services\Pdf\RenderedPdf;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;

/**
 * Renders a filled-in template as a letter on the company's letterhead: logo, name, address and VAT number of the
 * company, the date, the subject and the body. The text is printed escaped, so a template can never add markup.
 */
final readonly class LetterPdfService
{
    public function __construct(private PdfGenerator $generator, private TenantContext $tenantContext) {}

    public function render(?string $subject, string $body, ?string $recipientName = null): RenderedPdf
    {
        $tenant = $this->tenantContext->getTenant();
        $company = (array) ($tenant?->settings['preferences']['company'] ?? []);

        $content = $this->generator->render('documents.letter', [
            'tenant' => $tenant,
            'tenant_address_lines' => $this->addressLines($company),
            'branding' => DocumentTemplate::brandingFor($this->tenantContext->getTenantId(), 'letter'),
            'date' => now()->toDateString(),
            'recipient_name' => $recipientName,
            'subject' => $subject,
            'body' => $body,
        ]);

        return new RenderedPdf($content, Str::slug($subject ?: 'letter').'.pdf');
    }

    /**
     * @param  array<string, mixed>  $company
     * @return list<string>
     */
    private function addressLines(array $company): array
    {
        $lines = isset($company['street'])
            ? [trim($company['street'].' '.($company['house_number'] ?? '')), trim(($company['postal_code'] ?? '').' '.($company['city'] ?? ''))]
            : [(string) ($company['address_line_1'] ?? ''), (string) ($company['address_line_2'] ?? '')];

        return array_values(array_filter(array_map('trim', $lines)));
    }
}
