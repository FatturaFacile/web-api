<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Modules\OutpatientSurgeryClinic\Application\Commands\GenerateExportCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Application\Services\TariffService;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FlowType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\TariffSystem;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\MediDataXmlGenerator;
use Modules\OutpatientSurgeryClinic\Domain\Services\SdoAsaFlowBuilder;
use Modules\OutpatientSurgeryClinic\Domain\Services\SistemaTsPayloadBuilder;
use Modules\OutpatientSurgeryClinic\Models\ClinicBillingProfile;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Generates the regulatory flows of the episode: MediData XML (TARMED / TARDOC outpatient, SwissDRG inpatient, one payload per claim, supplementary LCA
 * included) for Switzerland, and the Sistema TS health expense payload and the SDO / ASA regional flow for Italy. The payloads are stored on the claims and
 * every generation is recorded on the audit ledger.
 */
final class GenerateExportHandler
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ProcedureFinder $finder,
        private readonly TariffService $tariffs,
        private readonly MediDataXmlGenerator $medidata,
        private readonly SistemaTsPayloadBuilder $sistemaTs,
        private readonly SdoAsaFlowBuilder $sdoAsa,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @return list<array{flow: string, claim_id: string|null, filename: string, content_type: string, checksum: string, payload: string}>
     *
     * @throws ClinicException procedure_not_found, export_not_supported, claims_not_split, billing_profile_incomplete, procedure_not_completed
     */
    public function handle(GenerateExportCommand $command): array
    {
        $procedure = $this->finder->find($command->procedureId);
        $flow = FlowType::from($command->flow);

        $expected = $flow === FlowType::MEDIDATA ? Jurisdiction::CH : Jurisdiction::IT;

        if ($procedure->jurisdiction !== $expected) {
            throw ClinicException::because('export_not_supported', ['flow' => $flow->value, 'jurisdiction' => $procedure->jurisdiction->value]);
        }

        if ($procedure->status !== ProcedureStatus::COMPLETED && $flow !== FlowType::SDO_ASA) {
            throw ClinicException::because('procedure_not_completed', ['status' => $procedure->status->value]);
        }

        $exports = match ($flow) {
            FlowType::MEDIDATA => $this->medidataExports($procedure),
            FlowType::SISTEMA_TS => $this->sistemaTsExports($procedure, $command->options),
            FlowType::SDO_ASA => $this->sdoAsaExports($procedure, $command->options),
        };

        $this->audit->event('EXPORTED', $procedure, ['flow' => $flow->value, 'files' => count($exports)]);

        return $exports;
    }

    /**
     * @return list<array{flow: string, claim_id: string|null, filename: string, content_type: string, checksum: string, payload: string}>
     */
    private function medidataExports(SurgicalProcedure $procedure): array
    {
        $profile = ClinicBillingProfile::query()->first();

        if ($profile === null || $profile->zsr_number === null || $profile->gln === null) {
            throw ClinicException::because('billing_profile_incomplete');
        }

        $claims = $this->claims($procedure);
        $tenant = Tenant::query()->findOrFail($this->tenantContext->getTenantId());
        $services = $this->services($procedure);
        $drg = $this->drg($procedure);
        $date = $procedure->closed_at?->toDateString() ?? $procedure->surgery_start_at->toDateString();
        $payers = $claims->map(static fn (ClinicInsuranceClaim $claim): array => [
            'sequence' => $claim->sequence,
            'payer_type' => $claim->payer_type->value,
            'payer_name' => $claim->payer_name,
            'covered' => (float) $claim->covered_amount,
            'patient' => (float) $claim->patient_amount,
        ])->values()->all();

        $exports = [];

        foreach ($claims as $claim) {
            $number = $claim->invoice_id !== null ? (string) $claim->invoice_id : $procedure->procedure_code.'-'.$claim->sequence;
            $payload = $this->medidata->generate([
                'invoice_number' => $number,
                'date' => $date,
                'currency' => $procedure->currency,
                'language' => (string) config('outpatient_surgery_clinic.switzerland.language', 'it'),
                'care_setting' => $procedure->care_setting->value,
                'tariff_system' => $procedure->tariff_system ?? TariffSystem::TARMED->value,
                'provider' => ['name' => (string) $tenant->name, 'zsr' => $profile->zsr_number, 'gln' => $profile->gln, 'canton' => $profile->canton],
                'patient' => ['name' => $procedure->patient_name, 'birth_date' => $procedure->patient_birth_date, 'insurance_number' => $procedure->patient_insurance_number],
                'treatment' => ['begin' => $procedure->surgery_start_at->toDateString(), 'end' => $date, 'reason' => 'disease'],
                'services' => $services,
                'drg' => $drg,
                'payers' => $payers,
                'total' => (float) $procedure->billable_amount,
                'patient_amount' => (float) $claim->patient_amount,
            ]);

            $checksum = hash('sha256', $payload);
            $claim->update(['flow_type' => FlowType::MEDIDATA->value, 'xml_payload' => $payload, 'xml_checksum' => $checksum]);

            $exports[] = $this->export(FlowType::MEDIDATA, (string) $claim->id, 'medidata-'.$procedure->procedure_code.'-'.$claim->sequence.'.xml', 'application/xml', $payload, $checksum);
        }

        return $exports;
    }

    /**
     * @param  array<string, mixed>  $options  payment_traceable, patient_opposition, payment_date
     * @return list<array{flow: string, claim_id: string|null, filename: string, content_type: string, checksum: string, payload: string}>
     */
    private function sistemaTsExports(SurgicalProcedure $procedure, array $options): array
    {
        $claim = $this->claims($procedure)->first(static fn (ClinicInsuranceClaim $item): bool => $item->payer_type === PayerType::SELF_PAY && (float) $item->patient_amount > 0);

        if ($claim === null) {
            // Nothing was paid by the patient: no health expense to report.
            return [];
        }

        $tenant = Tenant::query()->findOrFail($this->tenantContext->getTenantId());
        $sistema = (array) config('outpatient_surgery_clinic.italy.sistema_ts');
        $payload = $this->sistemaTs->generate([
            'owner_vat_number' => (string) $tenant->vat_number,
            'owner_tax_code' => $tenant->fiscal_code,
            'document_number' => $claim->invoice_id !== null ? (string) $claim->invoice_id : $procedure->procedure_code,
            'document_date' => ($procedure->closed_at ?? $procedure->surgery_start_at)->toDateString(),
            'payment_date' => (string) ($options['payment_date'] ?? now()->toDateString()),
            'payment_traceable' => (bool) ($options['payment_traceable'] ?? true),
            'patient_tax_code' => $procedure->patient_insurance_number,
            'patient_opposition' => (bool) ($options['patient_opposition'] ?? false),
            'flag_operation' => (string) $sistema['flag_operation'],
            'expenses' => [['expense_type' => (string) $sistema['expense_type'], 'amount' => (float) $claim->patient_amount, 'vat_rate' => (float) $sistema['vat_rate'], 'vat_nature' => (string) $sistema['vat_nature']]],
        ]);

        $checksum = hash('sha256', $payload);
        $claim->update(['flow_type' => FlowType::SISTEMA_TS->value, 'xml_payload' => $payload, 'xml_checksum' => $checksum]);

        return [$this->export(FlowType::SISTEMA_TS, (string) $claim->id, 'sistema-ts-'.$procedure->procedure_code.'.xml', 'application/xml', $payload, $checksum)];
    }

    /**
     * @param  array<string, mixed>  $options  period (YYYY-MM), private_practice, diagnosis_code
     * @return list<array{flow: string, claim_id: string|null, filename: string, content_type: string, checksum: string, payload: string}>
     */
    private function sdoAsaExports(SurgicalProcedure $procedure, array $options): array
    {
        $profile = ClinicBillingProfile::query()->first();

        if ($profile === null || $profile->structure_code === null) {
            throw ClinicException::because('billing_profile_incomplete');
        }

        $period = (string) ($options['period'] ?? ($procedure->closed_at ?? $procedure->surgery_start_at)->format('Y-m'));
        $from = $period.'-01 00:00:00';
        $to = date('Y-m-d H:i:s', (int) strtotime($from.' +1 month'));
        $stationary = $procedure->care_setting->value === 'stationary';

        $episodes = SurgicalProcedure::query()
            ->where('jurisdiction', Jurisdiction::IT->value)
            ->where('care_setting', $procedure->care_setting->value)
            ->where('status', ProcedureStatus::COMPLETED->value)
            ->where('surgery_start_at', '>=', $from)->where('surgery_start_at', '<', $to)
            ->with('claims')
            ->orderBy('surgery_start_at')->get();

        if ($episodes->doesntContain(static fn (SurgicalProcedure $item): bool => $item->id === $procedure->id) && $procedure->status === ProcedureStatus::COMPLETED) {
            $episodes->push($procedure);
        }

        $payload = $this->sdoAsa->generate([
            'structure_code' => $profile->structure_code,
            'flow_kind' => $stationary ? 'SDO' : 'ASA',
            'period' => $period,
            'episodes' => $episodes->map(fn (SurgicalProcedure $episode): array => [
                'episode_code' => $episode->procedure_code,
                'patient_hash' => substr(hash('sha256', (string) ($episode->patient_insurance_number ?: $episode->patient_reference)), 0, 16),
                'admission_date' => $episode->surgery_start_at->toDateString(),
                'discharge_date' => ($episode->closed_at ?? $episode->surgery_end_at)->toDateString(),
                'regime' => $stationary ? 'DH' : 'AMB',
                'diagnosis_code' => $options['diagnosis_code'] ?? null,
                'procedure_code' => (string) ($episode->tariff_code ?? $episode->procedure_code),
                'tariff_code' => $episode->tariff_code,
                'amount' => (float) $episode->billable_amount,
                'private_practice' => (bool) ($options['private_practice'] ?? true),
                'convention' => $episode->claims->first(static fn (ClinicInsuranceClaim $claim): bool => $claim->payer_type !== PayerType::SELF_PAY)?->payer_name,
            ])->values()->all(),
        ]);

        return [$this->export(FlowType::SDO_ASA, null, strtolower($stationary ? 'sdo' : 'asa').'-'.$period.'.txt', 'text/plain', $payload, hash('sha256', $payload))];
    }

    /**
     * @return Collection<int, ClinicInsuranceClaim>
     */
    private function claims(SurgicalProcedure $procedure)
    {
        $claims = ClinicInsuranceClaim::query()->where('surgical_procedure_id', $procedure->id)->orderBy('sequence')->get();

        if ($claims->isEmpty()) {
            throw ClinicException::because('claims_not_split');
        }

        return $claims;
    }

    /**
     * @return list<array{code: string, description: string, quantity: int, points: float, point_value: float, amount: float}>
     */
    private function services(SurgicalProcedure $procedure): array
    {
        $system = TariffSystem::tryFrom((string) $procedure->tariff_system);

        if ($system === null || $system === TariffSystem::SWISSDRG || $system === TariffSystem::IT_NOMENCLATURE) {
            return [];
        }

        $tariff = $this->tariffs->find($system->value, $procedure->tariff_code);
        $pointValue = $this->tariffs->pointValue($system);
        $amount = (float) $procedure->billable_amount;
        $points = $tariff !== null ? (float) $tariff->points : ($pointValue > 0 ? $amount / $pointValue : 0.0);

        return [['code' => (string) $procedure->tariff_code, 'description' => $procedure->procedure_name, 'quantity' => 1, 'points' => $points, 'point_value' => $pointValue, 'amount' => $amount]];
    }

    /**
     * @return array{code: string, cost_weight: float, base_rate: float}|null
     */
    private function drg(SurgicalProcedure $procedure): ?array
    {
        if ($procedure->tariff_system !== TariffSystem::SWISSDRG->value) {
            return null;
        }

        $tariff = $this->tariffs->find(TariffSystem::SWISSDRG->value, $procedure->tariff_code);
        $baseRate = $this->tariffs->baseRate();
        $weight = $tariff !== null ? (float) $tariff->points : ($baseRate > 0 ? (float) $procedure->billable_amount / $baseRate : 0.0);

        return ['code' => (string) $procedure->tariff_code, 'cost_weight' => $weight, 'base_rate' => $baseRate];
    }

    /**
     * @return array{flow: string, claim_id: string|null, filename: string, content_type: string, checksum: string, payload: string}
     */
    private function export(FlowType $flow, ?string $claimId, string $filename, string $contentType, string $payload, string $checksum): array
    {
        return ['flow' => $flow->value, 'claim_id' => $claimId, 'filename' => $filename, 'content_type' => $contentType, 'checksum' => $checksum, 'payload' => $payload];
    }
}
