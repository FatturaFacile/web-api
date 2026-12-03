<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Contracts\PdfGenerator;
use App\Services\Tenancy\TenantContext;
use Modules\DangerousGoods\Application\Exceptions\DangerousGoodsException;
use Modules\DangerousGoods\Models\AdrDriverCertificate;
use Modules\DangerousGoods\Models\AdrVehicleProfile;
use Modules\DangerousGoods\Models\DeliveryNoteAdrSummary;
use Modules\Invoicing\Models\SalesDeliveryNote;

/**
 * Written instructions of the carrier (ADR 5.4.3) in the language of the driver, with the load, the vehicle and the driver of a delivery note, and the
 * ADR annex printed with the delivery note itself.
 */
final class AdrInstructionsService
{
    public function __construct(
        private readonly AdrComplianceService $compliance,
        private readonly AdrDictionary $dictionary,
        private readonly PdfGenerator $pdf,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{content: string, filename: string}
     */
    public function instructionsPdf(SalesDeliveryNote $note, ?string $language): array
    {
        $evaluation = $this->compliance->forDeliveryNote($note, $language, false);

        if ($evaluation['has_dangerous_goods'] !== true) {
            throw DangerousGoodsException::because('NO_DANGEROUS_GOODS');
        }

        $language = (string) $evaluation['language'];
        $summary = DeliveryNoteAdrSummary::query()->where('delivery_note_id', $note->id)->first();
        $driver = $summary?->driver_certificate_id !== null ? AdrDriverCertificate::query()->find($summary->driver_certificate_id) : null;
        $vehicle = $summary?->vehicle_profile_id !== null ? AdrVehicleProfile::query()->find($summary->vehicle_profile_id) : null;

        $classes = array_values(array_unique(array_map(static fn (array $line): string => explode('.', (string) $line['hazard_class'])[0], $evaluation['lines'])));
        sort($classes);

        $content = $this->pdf->render('dangerous-goods::instructions', [
            'text' => $this->dictionary->phrases($language, 'ADR.INSTR.'),
            'print' => $this->dictionary->phrases($language, 'ADR.PRINT.'),
            'language' => $language,
            'note' => $note,
            'tenant' => $this->tenantContext->getTenant(),
            'evaluation' => $evaluation,
            'classes' => $classes,
            'driver' => $driver,
            'vehicle' => $vehicle,
            'generatedAt' => now()->format('Y-m-d H:i'),
        ]);

        return ['content' => $content, 'filename' => 'adr-instructions-'.preg_replace('/[^A-Za-z0-9._-]/', '_', (string) $note->ddt_number).'.pdf'];
    }
}
