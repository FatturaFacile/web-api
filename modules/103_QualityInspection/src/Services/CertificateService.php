<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use App\Contracts\PdfGenerator;
use Illuminate\Support\Facades\App;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\QualityInspection\Application\Commands\GenerateCertificateOfAnalysisPdfCommand;
use Modules\QualityInspection\Contracts\ErpGateway;
use Modules\QualityInspection\Domain\Enums\CheckType;
use Modules\QualityInspection\Domain\Enums\InspectionResult;
use Modules\QualityInspection\Domain\Enums\InspectionStatus;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;
use Modules\QualityInspection\Models\QiCertificate;
use Modules\QualityInspection\Models\QiCheckParameter;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiInspectionMeasurement;

/**
 * Generates the EN 10204 certificates of an inspection: 2.1 (declaration of compliance with the order, no results) and 3.1 (inspection
 * certificate with the measured values and tolerances, validated by the inspector). The PDF is rendered in the locale asked (it, de, fr,
 * en; the -CH and -IT variants share the language), stored on the private disk and optionally attached to an outbound delivery note.
 */
final readonly class CertificateService
{
    public const array Types = ['2.1', '3.1'];

    public function __construct(
        private PdfGenerator $pdf,
        private QiDictionary $dictionary,
        private QiNumbers $numbers,
        private QiLedger $ledger,
        private ErpGateway $erp,
    ) {}

    public function handle(GenerateCertificateOfAnalysisPdfCommand $command): QiCertificate
    {
        if (! in_array($command->certificateType, self::Types, true)) {
            throw QualityInspectionException::because('certificate_type_invalid');
        }

        /** @var QiInspection $inspection */
        $inspection = QiInspection::query()->with(['plan.parameters', 'measurements'])->findOrFail($command->inspectionId);

        if ($inspection->status !== InspectionStatus::COMPLETED->value || ! in_array($inspection->result, [InspectionResult::PASS->value, InspectionResult::CONDITIONAL_PASS->value], true)) {
            throw QualityInspectionException::because('inspection_not_released');
        }

        $language = $this->dictionary->language($command->locale);
        $number = '';
        $stored = DB::transaction(function () use ($inspection, $command, $language, &$number): QiCertificate {
            $number = $this->numbers->next('qi_certificates', QiNumbers::Certificate, $inspection->tenant_id);
            $content = $this->render($inspection, $command, $number, $language);
            $path = QiStorage::directory($inspection->tenant_id, 'certificates').'/'.$number.'-'.$language.'.pdf';
            Storage::disk(QiStorage::disk())->put($path, $content);

            return QiCertificate::create([
                'tenant_id' => $inspection->tenant_id,
                'number' => $number,
                'inspection_id' => $inspection->id,
                'certificate_type' => $command->certificateType,
                'locale' => $language,
                'file_path' => $path,
                'file_size' => strlen($content),
                'delivery_note_id' => $command->deliveryNoteId,
                'generated_by' => $command->actorId,
                'generated_at' => now(),
            ]);
        });

        if ($command->deliveryNoteId !== null) {
            $this->erp->attachToDeliveryNote($command->deliveryNoteId, $stored->file_path, $number.'.pdf', 'application/pdf', $stored->file_size, $command->actorId);
        }

        $this->ledger->record('QI_CERTIFICATE_GENERATED', $stored, ['inspection' => $inspection->number, 'type' => $stored->certificate_type, 'locale' => $language]);

        return $stored;
    }

    public function content(QiCertificate $certificate): string
    {
        return (string) Storage::disk(QiStorage::disk())->get($certificate->file_path);
    }

    private function render(QiInspection $inspection, GenerateCertificateOfAnalysisPdfCommand $command, string $number, string $language): string
    {
        $previous = App::getLocale();
        App::setLocale($language);

        try {
            return $this->pdf->render('quality-inspection::certificate', [
                'language' => $language,
                'text' => $this->dictionary->texts($language, 'QI.PDF.'),
                'type' => $command->certificateType,
                'number' => $number,
                'issuedAt' => now()->format('d.m.Y'),
                'inspection' => $inspection,
                'company' => (string) DB::table('tenants')->where('id', $inspection->tenant_id)->value('name'),
                'product' => $inspection->product_id === null ? null : DB::table('products')->where('id', $inspection->product_id)->first(['sku', 'name']),
                'inspector' => $inspection->inspector_id === null ? null : (string) DB::table('users')->where('id', $inspection->inspector_id)->value('name'),
                'rows' => $this->rows($inspection),
            ]);
        } finally {
            App::setLocale($previous);
        }
    }

    /**
     * One row per parameter with the statistics of the measured values and the verdict.
     *
     * @return list<array<string, mixed>>
     */
    private function rows(QiInspection $inspection): array
    {
        $rows = [];

        foreach ($inspection->plan->parameters as $parameter) {
            /** @var QiCheckParameter $parameter */
            $measurements = $inspection->measurements->where('parameter_id', $parameter->id);
            $values = $measurements->pluck('measured_value')->filter(static fn ($value): bool => $value !== null)->map(static fn ($value): float => (float) $value);
            $failed = $measurements->contains(static fn (QiInspectionMeasurement $measurement): bool => $measurement->passed === false);

            $rows[] = [
                'name' => $parameter->name,
                'quantitative' => $parameter->check_type === CheckType::QUANTITATIVE_MEASUREMENT->value,
                'check_type' => $parameter->check_type,
                'unit' => $parameter->unit,
                'nominal' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value,
                'lsl' => $parameter->lowerLimit(),
                'usl' => $parameter->upperLimit(),
                'count' => $measurements->count(),
                'min' => $values->isEmpty() ? null : $values->min(),
                'max' => $values->isEmpty() ? null : $values->max(),
                'mean' => $values->isEmpty() ? null : round($values->avg(), 5),
                'passed' => ! $failed,
            ];
        }

        return $rows;
    }
}
