<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Illuminate\Support\Facades\Auth;
use Modules\DangerousGoods\Application\Exceptions\DangerousGoodsException;
use Modules\DangerousGoods\Domain\Services\Adr1000PointsCalculator;
use Modules\DangerousGoods\Domain\Services\AdrTransportDocumentFormatter;
use Modules\DangerousGoods\Domain\Services\MixedLoadingCompatibilityValidator;
use Modules\DangerousGoods\Domain\Services\TunnelCodeResolver;
use Modules\DangerousGoods\Domain\ValueObjects\AdrLine;
use Modules\DangerousGoods\Domain\ValueObjects\MixedLoadingResult;
use Modules\DangerousGoods\Domain\ValueObjects\PointsResult;
use Modules\DangerousGoods\Models\AdrDriverCertificate;
use Modules\DangerousGoods\Models\AdrMixedLoadingRule;
use Modules\DangerousGoods\Models\AdrVehicleProfile;
use Modules\DangerousGoods\Models\DeliveryNoteAdrSummary;
use Modules\Invoicing\Models\SalesDeliveryNote;

/**
 * ADR compliance of a transport unit: the 1,000 point rule, the most restrictive tunnel code, the mixed loading check and the checks of the driver certificate
 * (CFP ADR) and of the vehicle equipment, with the official ADR 5.4.1.1.1 descriptions of the lines. It runs on the lines of a delivery note (and stores the
 * snapshot with it) or on a simulation payload (order draft, multi-drop tour).
 */
final class AdrComplianceService
{
    public function __construct(
        private readonly AdrLineAssembler $assembler,
        private readonly Adr1000PointsCalculator $calculator,
        private readonly MixedLoadingCompatibilityValidator $mixedLoading,
        private readonly AdrTransportDocumentFormatter $formatter,
        private readonly TunnelCodeResolver $tunnels,
        private readonly AdrDictionary $dictionary,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * Evaluation of a delivery note; the snapshot is stored with it.
     *
     * @return array<string, mixed>
     */
    public function forDeliveryNote(SalesDeliveryNote $note, ?string $language = null, bool $persist = true): array
    {
        $assembled = $this->assembler->fromDeliveryNote((string) $note->id);
        $summary = DeliveryNoteAdrSummary::query()->where('delivery_note_id', $note->id)->first();
        $driver = $summary?->driver_certificate_id !== null ? AdrDriverCertificate::query()->find($summary->driver_certificate_id) : null;
        $vehicle = $summary?->vehicle_profile_id !== null
            ? AdrVehicleProfile::query()->find($summary->vehicle_profile_id)
            : ($note->carrier_license_plate !== null ? AdrVehicleProfile::query()->where('license_plate', $note->carrier_license_plate)->first() : null);

        $date = $note->departure_time !== null ? CarbonImmutable::instance($note->departure_time) : CarbonImmutable::parse($note->date ?? now());
        $evaluation = $this->evaluate($assembled['lines'], $assembled['unclassified'], $driver, $vehicle, $date, $language);

        if ($persist && $assembled['lines'] !== []) {
            $this->storeSnapshot($note, $evaluation, $driver, $vehicle);
        }

        return $evaluation;
    }

    public function findNote(string $deliveryNoteId): SalesDeliveryNote
    {
        return SalesDeliveryNote::query()->find($deliveryNoteId) ?? throw DangerousGoodsException::because('DELIVERY_NOTE_NOT_FOUND', [], 404);
    }

    /**
     * Real-time simulation of an order draft or a multi-drop tour.
     *
     * @param  list<array{product_id: string, quantity: float|int|string, unit?: string|null, description?: string|null}>  $items
     * @return array<string, mixed>
     */
    public function simulate(array $items, ?string $driverCertificateId, ?string $vehicleProfileId, ?string $date, ?string $language): array
    {
        $assembled = $this->assembler->fromRows($items);
        $driver = $driverCertificateId !== null ? AdrDriverCertificate::query()->find($driverCertificateId) : null;
        $vehicle = $vehicleProfileId !== null ? AdrVehicleProfile::query()->find($vehicleProfileId) : null;

        return $this->evaluate($assembled['lines'], $assembled['unclassified'], $driver, $vehicle, $date !== null ? CarbonImmutable::parse($date) : CarbonImmutable::now(), $language);
    }

    /**
     * Blocks the dispatch of a delivery note that mixes goods the ADR forbids to load together (a 422 problem with the conflicting pairs).
     */
    public function guardDispatch(SalesDeliveryNote $note): void
    {
        $evaluation = $this->forDeliveryNote($note);

        if ($evaluation['blocked'] === true) {
            throw DangerousGoodsException::because('MIXED_LOADING_PROHIBITED', ['violations' => $evaluation['mixed_loading']['violations']]);
        }
    }

    /**
     * @param  list<AdrLine>  $lines
     * @param  list<string>  $unclassified
     * @return array<string, mixed>
     */
    public function evaluate(array $lines, array $unclassified, ?AdrDriverCertificate $driver, ?AdrVehicleProfile $vehicle, CarbonInterface $date, ?string $language = null): array
    {
        $language = $this->documentLanguage($language);
        $phrases = $this->dictionary->phrases($language, 'ADR.PRINT.');
        $points = $this->calculator->calculate($lines);
        $mixed = $this->mixedLoading->validate($lines, $this->rules());

        $driverCheck = $this->driverCheck($points, $lines, $driver, $date);
        $vehicleCheck = $this->vehicleCheck($points, $vehicle, $date);
        $warnings = $points->warnings;

        foreach ($unclassified as $productId) {
            $warnings[] = ['code' => 'UN_ENTRY_MISSING', 'severity' => 'warning', 'context' => ['product_id' => $productId]];
        }

        foreach ([...$driverCheck['issues'], ...$vehicleCheck['issues']] as $issue) {
            $warnings[] = $issue;
        }

        foreach ($mixed->ofRule('conditional_segregation') as $violation) {
            $warnings[] = ['code' => 'MIXED_LOADING_SEGREGATION', 'severity' => 'warning', 'context' => $violation];
        }

        $warnings = array_map(fn (array $warning): array => $this->describe($warning, $language), $warnings);

        return [
            'language' => $language,
            'points' => $points->toArray(),
            'mixed_loading' => $this->describeMixed($mixed, $language),
            'driver' => $driverCheck['summary'],
            'vehicle' => $vehicleCheck['summary'],
            'lines' => array_map(fn (AdrLine $line): array => $this->lineSummary($line, $language, $phrases), $lines),
            'statements' => $this->statements($points, $phrases),
            'requirements' => array_map(fn (string $code): array => ['code' => $code, 'text' => $this->dictionary->text($language, 'ADR.REQ.'.$code)], $points->requirements),
            'warnings' => $warnings,
            'blocked' => $mixed->hasProhibited(),
            'has_dangerous_goods' => $lines !== [],
        ];
    }

    /**
     * Language of the printed ADR documents: the requested one, else the language of the country of the company (the origin of the transport).
     */
    public function documentLanguage(?string $requested): string
    {
        if ($requested !== null && in_array(strtolower($requested), (array) config('dangerous_goods.languages', []), true)) {
            return strtolower($requested);
        }

        $country = strtoupper((string) ($this->tenantContext->getTenant()?->country ?? ''));
        $byCountry = ['IT' => 'it', 'DE' => 'de', 'AT' => 'de', 'FR' => 'fr', 'CH' => 'de'];

        return $byCountry[$country] ?? $this->dictionary->language(Auth::user()?->locale ?? app()->getLocale());
    }

    /**
     * Global rules overridden by the pairs the company defined itself.
     *
     * @return list<array{class_a: string, class_b: string, rule: string, reason_code: string, source: string}>
     */
    public function rules(): array
    {
        $tenantId = $this->tenantContext->getTenantId();
        $byPair = [];

        $rows = AdrMixedLoadingRule::query()->get()->sortBy(static fn (AdrMixedLoadingRule $row): int => $row->tenant_id === null ? 0 : 1);

        foreach ($rows as $row) {
            if ($row->tenant_id !== null && $row->tenant_id !== $tenantId) {
                continue;
            }

            $pair = [$row->class_a, $row->class_b];
            sort($pair);
            $byPair[implode('|', $pair)] = [
                'class_a' => $row->class_a, 'class_b' => $row->class_b, 'rule' => $row->rule->value,
                'reason_code' => $row->reason_code, 'source' => $row->source->value,
            ];
        }

        return array_values($byPair);
    }

    /**
     * @param  list<AdrLine>  $lines
     * @return array{summary: array<string, mixed>, issues: list<array<string, mixed>>}
     */
    private function driverCheck(PointsResult $points, array $lines, ?AdrDriverCertificate $driver, CarbonInterface $date): array
    {
        if (! $points->requiresFullAdr) {
            return ['summary' => ['checked' => false, 'valid' => null, 'certificate_id' => $driver?->id], 'issues' => []];
        }

        $issues = [];

        if ($driver === null) {
            $issues[] = ['code' => 'DRIVER_CERTIFICATE_MISSING', 'severity' => 'error', 'context' => []];
        } else {
            if ($driver->cfp_adr_expiry_date->isBefore($date->startOfDay())) {
                $issues[] = ['code' => 'DRIVER_CFP_EXPIRED', 'severity' => 'error', 'context' => ['driver' => $driver->driver_name, 'expiry' => $driver->cfp_adr_expiry_date->toDateString()]];
            }

            $uncovered = $this->uncoveredClasses($driver, $lines);

            if ($uncovered !== []) {
                $issues[] = ['code' => 'DRIVER_CFP_CLASS_NOT_COVERED', 'severity' => 'error', 'context' => ['driver' => $driver->driver_name, 'classes' => implode(', ', $uncovered)]];
            }
        }

        return ['summary' => ['checked' => true, 'valid' => $issues === [], 'certificate_id' => $driver?->id], 'issues' => $issues];
    }

    /**
     * The base ADR course covers every class but 1 and 7; those two and the tanks need the specialisation listed on the certificate.
     *
     * @param  list<AdrLine>  $lines
     * @return list<string>
     */
    private function uncoveredClasses(AdrDriverCertificate $driver, array $lines): array
    {
        $covered = array_map('strval', $driver->cfp_adr_classes);
        $uncovered = [];

        foreach ($lines as $line) {
            $class = explode('.', $line->hazardClass)[0];
            $ok = in_array($class, $covered, true) || (! in_array($class, ['1', '7'], true) && (in_array('base', $covered, true) || in_array('*', $covered, true)));

            if (! $ok && ! in_array($class, $uncovered, true)) {
                $uncovered[] = $class;
            }
        }

        return $uncovered;
    }

    /**
     * @return array{summary: array<string, mixed>, issues: list<array<string, mixed>>}
     */
    private function vehicleCheck(PointsResult $points, ?AdrVehicleProfile $vehicle, CarbonInterface $date): array
    {
        if (! $points->requiresFullAdr) {
            return ['summary' => ['checked' => false, 'valid' => null, 'vehicle_profile_id' => $vehicle?->id], 'issues' => []];
        }

        $issues = [];

        if ($vehicle === null) {
            $issues[] = ['code' => 'VEHICLE_PROFILE_MISSING', 'severity' => 'error', 'context' => []];
        } else {
            if (! $vehicle->has_orange_plates) {
                $issues[] = ['code' => 'ORANGE_PLATES_MISSING', 'severity' => 'error', 'context' => ['plate' => $vehicle->license_plate]];
            }

            if (! $vehicle->has_adr_equipment_kit) {
                $issues[] = ['code' => 'ADR_KIT_MISSING', 'severity' => 'error', 'context' => ['plate' => $vehicle->license_plate]];
            }

            if ($vehicle->adr_vehicle_certificate_expiry !== null && $vehicle->adr_vehicle_certificate_expiry->isBefore($date->startOfDay())) {
                $issues[] = ['code' => 'VEHICLE_CERTIFICATE_EXPIRED', 'severity' => 'error', 'context' => ['plate' => $vehicle->license_plate, 'expiry' => $vehicle->adr_vehicle_certificate_expiry->toDateString()]];
            }

            if ($vehicle->tunnel_permit_category !== null && $points->restrictiveTunnelCode !== null && ! $this->tunnels->mayPass($points->restrictiveTunnelCode, $vehicle->tunnel_permit_category)) {
                $issues[] = ['code' => 'TUNNEL_CATEGORY_FORBIDDEN', 'severity' => 'warning', 'context' => ['code' => $points->restrictiveTunnelCode, 'category' => $vehicle->tunnel_permit_category]];
            }
        }

        return ['summary' => ['checked' => true, 'valid' => $issues === [], 'vehicle_profile_id' => $vehicle?->id], 'issues' => $issues];
    }

    /**
     * @param  array<string, string>  $phrases
     * @return array<string, mixed>
     */
    private function lineSummary(AdrLine $line, string $language, array $phrases): array
    {
        return [
            'key' => $line->key,
            'product_id' => $line->productId,
            'un_number' => $line->unNumber,
            'hazard_class' => $line->hazardClass,
            'labels' => $line->labels,
            'packing_group' => $line->packingGroup,
            'transport_category' => $line->transportCategory,
            'tunnel_code' => $line->tunnelCode,
            'net_quantity' => $line->netQuantity(),
            'quantity_basis' => $line->basis->value,
            'is_limited_quantity' => $line->isLimitedQuantity,
            'is_excepted_quantity' => $line->isExceptedQuantity,
            'official_description' => $this->formatter->description($line, $language, $phrases),
        ];
    }

    /**
     * @param  array<string, string>  $phrases
     * @return list<string>
     */
    private function statements(PointsResult $points, array $phrases): array
    {
        $statements = [];

        if ($points->isExempt() && $points->totalPoints > 0.0) {
            $statements[] = $this->formatter->exemptionStatement($points->totalPoints, $points->threshold, $phrases);
        }

        if ($points->limitedQuantityGrossKg > 0.0) {
            $statements[] = $this->formatter->limitedQuantityStatement($points->limitedQuantityGrossKg, $phrases);
        }

        return array_values(array_filter($statements, static fn (string $statement): bool => $statement !== ''));
    }

    /**
     * @param  array<string, mixed>  $warning
     * @return array<string, mixed>
     */
    private function describe(array $warning, string $language): array
    {
        $context = (array) ($warning['context'] ?? []);
        $scalars = array_filter($context, 'is_scalar');

        return [
            'code' => $warning['code'],
            'severity' => $warning['severity'] ?? 'warning',
            'text' => $this->dictionary->text($language, 'ADR.WARN.'.$warning['code'], $scalars),
            'context' => $context,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function describeMixed(MixedLoadingResult $mixed, string $language): array
    {
        $result = $mixed->toArray();
        $result['violations'] = array_map(fn (array $violation): array => $violation + [
            'reason' => $this->dictionary->text($language, 'ADR.REASON.'.$violation['reason_code'], ['class_a' => $violation['class_a'], 'class_b' => $violation['class_b']]),
        ], $mixed->violations);

        return $result;
    }

    /**
     * @param  array<string, mixed>  $evaluation
     */
    private function storeSnapshot(SalesDeliveryNote $note, array $evaluation, ?AdrDriverCertificate $driver, ?AdrVehicleProfile $vehicle): void
    {
        /** @var array<string, mixed> $points */
        $points = $evaluation['points'];

        DeliveryNoteAdrSummary::query()->updateOrCreate(['delivery_note_id' => $note->id], [
            'total_adr_points' => $points['total_points'],
            'is_1000_points_exempt' => $points['is_1000_points_exempt'],
            'has_mixed_loading_violation' => $evaluation['mixed_loading']['has_prohibited'] || $evaluation['mixed_loading']['has_conditional'],
            'restrictive_tunnel_code' => $points['restrictive_tunnel_code'],
            'category_breakdown_json' => $points['category_breakdown'],
            'driver_adr_valid' => $evaluation['driver']['valid'],
            'adr_validation_warnings_json' => array_map(static fn (array $warning): array => ['code' => $warning['code'], 'severity' => $warning['severity'], 'context' => $warning['context']], $evaluation['warnings']),
            'driver_certificate_id' => $driver?->id,
            'vehicle_profile_id' => $vehicle?->id,
            'calculated_at' => now(),
        ]);
    }
}
