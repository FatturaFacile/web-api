<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Contracts\PdfGenerator;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Domain\Enums\DeclarationStatus;
use Modules\PackagingCompliance\Models\EnvironmentalDeclaration;
use Modules\PackagingCompliance\Models\EnvironmentalDeclarationLine;

/**
 * Stored periodic declarations: listing, finalization and the CSV / XML / PDF export.
 */
final class DeclarationService
{
    public function __construct(
        private readonly PackagingDictionary $dictionary,
        private readonly PdfGenerator $pdf,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  country_iso, form, status
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return EnvironmentalDeclaration::query()
            ->with('lines')
            ->when(! empty($filters['country_iso']), static fn (Builder $query) => $query->where('country_iso', strtoupper((string) $filters['country_iso'])))
            ->when(! empty($filters['form']), static fn (Builder $query) => $query->where('consortium_or_form_code', $filters['form']))
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->orderByDesc('period_start')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function find(string $id): EnvironmentalDeclaration
    {
        return EnvironmentalDeclaration::query()->with('lines')->find($id) ?? throw PackagingComplianceException::because('declaration_not_found', [], 404);
    }

    public function finalize(string $id, ?string $userId): EnvironmentalDeclaration
    {
        $declaration = $this->find($id);

        if ($declaration->status !== DeclarationStatus::Draft->value) {
            throw PackagingComplianceException::because('declaration_not_draft');
        }

        $declaration->forceFill(['status' => DeclarationStatus::Finalized->value, 'finalized_at' => now(), 'finalized_by' => $userId])->save();

        return $declaration;
    }

    /**
     * @return array{content: string, filename: string, mime: string}
     */
    public function export(string $id, string $format): array
    {
        $declaration = $this->find($id);
        $locale = $this->dictionary->requestLocale();
        $base = strtolower($declaration->consortium_or_form_code).'-'.$declaration->period_start->format('Ymd').'-'.$declaration->period_end->format('Ymd');

        $file = match ($format) {
            'csv' => ['content' => $this->csv($declaration, $locale), 'filename' => $base.'.csv', 'mime' => 'text/csv'],
            'xml' => ['content' => $this->xml($declaration), 'filename' => $base.'.xml', 'mime' => 'application/xml'],
            'pdf' => ['content' => $this->pdf->render('packaging-compliance::declaration', [
                'text' => $this->phrases($locale, 'PKG.EXPORT.'),
                'form' => $this->dictionary->label($locale, 'FORM', $declaration->consortium_or_form_code),
                'declaration' => $declaration,
                'tenant' => $this->tenantContext->getTenant(),
                'generatedAt' => now()->format('Y-m-d H:i'),
            ]), 'filename' => $base.'.pdf', 'mime' => 'application/pdf'],
            default => throw PackagingComplianceException::because('export_format_unsupported'),
        };

        if ($declaration->status === DeclarationStatus::Finalized->value) {
            $declaration->forceFill(['status' => DeclarationStatus::Exported->value, 'exported_at' => now()])->save();
        }

        return $file;
    }

    private function csv(EnvironmentalDeclaration $declaration, string $locale): string
    {
        $text = $this->phrases($locale, 'PKG.EXPORT.');
        $delimiter = (string) config('packaging_compliance.declarations.csv_delimiter', ';');
        $stream = fopen('php://temp', 'r+');

        $put = static function (array $row) use ($stream, $delimiter): void {
            fputcsv($stream, $row, $delimiter, '"', '\\');
        };

        $put([$text['FORM'] ?? 'FORM', $declaration->consortium_or_form_code, $text['PERIOD'] ?? 'PERIOD', $declaration->period_start->toDateString(), $declaration->period_end->toDateString()]);
        $put([
            $text['COL_CODE'] ?? 'CODE', $text['COL_MATERIAL'] ?? 'MATERIAL', $text['COL_WEIGHT_KG'] ?? 'WEIGHT_KG', $text['COL_WEIGHT_TONS'] ?? 'WEIGHT_TONS', $text['COL_UNITS'] ?? 'UNITS',
            $text['COL_EXEMPT_WEIGHT_KG'] ?? 'EXEMPT_WEIGHT_KG', $text['COL_EXEMPT_AMOUNT'] ?? 'EXEMPT_AMOUNT', $text['COL_NET_WEIGHT_KG'] ?? 'NET_WEIGHT_KG',
            $text['COL_NET_UNITS'] ?? 'NET_UNITS', $text['COL_CONTRIBUTION'] ?? 'CONTRIBUTION', $text['COL_CURRENCY'] ?? 'CURRENCY',
        ]);

        /** @var EnvironmentalDeclarationLine $line */
        foreach ($declaration->lines as $line) {
            $put([
                $line->tariff_code, $line->material ?? '', (string) $line->total_weight_kg, (string) $line->total_weight_tons, (string) $line->total_units,
                (string) $line->exempt_weight_kg, (string) $line->exempt_amount, (string) $line->net_weight_kg, (string) $line->net_units,
                (string) $line->contribution_amount, $declaration->currency,
            ]);
        }

        $put([$text['TOTAL'] ?? 'TOTAL', '', (string) $declaration->total_weight_kg, '', (string) $declaration->total_units, '', (string) $declaration->exempt_amount, '', '', (string) $declaration->total_amount, $declaration->currency]);

        rewind($stream);

        return "\xEF\xBB\xBF".(string) stream_get_contents($stream);
    }

    private function xml(EnvironmentalDeclaration $declaration): string
    {
        $dom = new \DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $root = $dom->createElement('EnvironmentalDeclaration');
        $root->setAttribute('form', $declaration->consortium_or_form_code);
        $root->setAttribute('country', $declaration->country_iso);
        $root->setAttribute('periodType', $declaration->period_type);
        $root->setAttribute('from', $declaration->period_start->toDateString());
        $root->setAttribute('to', $declaration->period_end->toDateString());
        $root->setAttribute('currency', $declaration->currency);
        $dom->appendChild($root);

        $tenant = $this->tenantContext->getTenant();
        $declarant = $dom->createElement('Declarant');
        $declarant->appendChild($dom->createElement('Name', htmlspecialchars((string) ($tenant->legal_name ?? $tenant->name ?? ''))));
        $declarant->appendChild($dom->createElement('VatNumber', htmlspecialchars((string) ($tenant->vat_number ?? ''))));
        $root->appendChild($declarant);

        $lines = $dom->createElement('Lines');

        /** @var EnvironmentalDeclarationLine $line */
        foreach ($declaration->lines as $line) {
            $node = $dom->createElement('Line');
            $node->setAttribute('code', $line->tariff_code);

            if ($line->material !== null) {
                $node->setAttribute('material', $line->material);
            }

            foreach ([
                'WeightKg' => $line->total_weight_kg, 'WeightTons' => $line->total_weight_tons, 'Units' => $line->total_units, 'ExemptWeightKg' => $line->exempt_weight_kg,
                'ExemptAmount' => $line->exempt_amount, 'NetWeightKg' => $line->net_weight_kg, 'NetUnits' => $line->net_units, 'Contribution' => $line->contribution_amount,
            ] as $name => $value) {
                $node->appendChild($dom->createElement($name, (string) $value));
            }

            $lines->appendChild($node);
        }

        $root->appendChild($lines);
        $totals = $dom->createElement('Totals');

        foreach (['WeightKg' => $declaration->total_weight_kg, 'Units' => $declaration->total_units, 'ExemptAmount' => $declaration->exempt_amount, 'Contribution' => $declaration->total_amount] as $name => $value) {
            $totals->appendChild($dom->createElement($name, (string) $value));
        }

        $root->appendChild($totals);

        return (string) $dom->saveXML();
    }

    /**
     * @return array<string, string>
     */
    private function phrases(string $locale, string $prefix): array
    {
        $result = [];

        foreach ($this->dictionary->texts($locale) as $key => $text) {
            if (str_starts_with($key, $prefix)) {
                $result[substr($key, strlen($prefix))] = $text;
            }
        }

        return $result;
    }
}
