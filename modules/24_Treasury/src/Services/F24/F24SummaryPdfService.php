<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use App\Contracts\PdfGenerator;
use App\Services\Pdf\RenderedPdf;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\Treasury\Models\F24Delegation;

/**
 * A printable summary of an F24 delegation: taxpayer, payment date, the lines grouped by section and the totals. It is
 * a working paper for the payer and the accountant, not the official form: the payment is made with the telematic file
 * or the form of the Agenzia delle Entrate, and the summary says so.
 */
final readonly class F24SummaryPdfService
{
    public function __construct(private PdfGenerator $generator, private TenantContext $tenantContext) {}

    public function render(F24Delegation $delegation): RenderedPdf
    {
        $delegation->loadMissing('lines');

        $sections = $delegation->lines
            ->groupBy('section')
            ->map(static fn ($lines): array => [
                'lines' => $lines->map(static fn ($line): array => [
                    'tax_code' => $line->tax_code,
                    'institution_code' => $line->institution_code,
                    'reference_number' => $line->reference_number,
                    'installment' => $line->installment,
                    'reference_period' => $line->reference_period,
                    'reference_year' => $line->reference_year,
                    'debit_amount' => (string) $line->debit_amount,
                    'credit_amount' => (string) $line->credit_amount,
                ])->all(),
                'debit' => $lines->reduce(static fn (string $sum, $line): string => Decimal::add($sum, (string) $line->debit_amount), '0.00'),
                'credit' => $lines->reduce(static fn (string $sum, $line): string => Decimal::add($sum, (string) $line->credit_amount), '0.00'),
            ])
            ->all();

        $content = $this->generator->render('documents.f24-summary', [
            'tenant' => $this->tenantContext->getTenant(),
            'delegation' => $delegation,
            'sections' => $sections,
        ]);

        return new RenderedPdf($content, Str::slug('f24-'.$delegation->payment_date->toDateString().'-'.$delegation->taxpayer_name).'.pdf');
    }
}
