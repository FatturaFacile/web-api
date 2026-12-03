<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\AssetCategory;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\Quality\Models\QmsInstrument;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Models\WorkOrderTask;
use Modules\QualityMaintenance\Services\ConditionMonitoringService;
use Modules\QualityMaintenance\Services\EightDService;
use Modules\QualityMaintenance\Services\InspectionPlanService;
use Modules\QualityMaintenance\Services\InspectionService;
use Modules\QualityMaintenance\Services\MaintenancePlanService;
use Modules\QualityMaintenance\Services\NcrService;
use Modules\QualityMaintenance\Services\PlantAssetService;
use Modules\QualityMaintenance\Services\WorkOrderService;

/**
 * Demo data of the integrated quality and maintenance module (Mod 066), for every existing company that has no demo inspection plan yet: measuring
 * instruments (calibrated, due soon, overdue, retired), three active inspection plans (incoming, in process, final) with quantitative, qualitative and
 * attribute characteristics, inspections that passed, were approved with a reserve and were rejected (with the non-conformity opened automatically), non-conformities
 * with costs and containment, two 8D reports at different disciplines, a small plant tree (site, line, machines, sub-assemblies) with criticality and meters,
 * preventive, meter based and predictive maintenance plans, condition rules with warning and critical readings and maintenance work orders in every status,
 * including a breakdown with downtime and a predictive one opened by a critical reading. Everything goes through the module services, so the invariants
 * (numbering, ledger, plan advance, plant status) hold. Idempotent. Not part of TestingSeeder.
 */
final class QualityMaintenanceDemoSeeder extends Seeder
{
    private const string Sentinel = 'INC-STEEL-BAR';

    public function run(): void
    {
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (InspectionPlan::query()->where('code', self::Sentinel)->exists()) {
            return;
        }

        $italian = $tenant->country !== 'CH';
        $actor = $tenant->users()->orderBy('users.created_at')->first();
        $actorId = $actor instanceof User ? (string) $actor->id : null;

        DB::transaction(function () use ($tenant, $italian, $actorId): void {
            $instruments = $this->instruments($tenant, $italian);
            $this->qualityManagement($italian, $actorId, $instruments['caliper']);
            $this->maintenance($tenant, $italian, $actorId);
        });
    }

    /**
     * @return array<string, string> instrument id by role
     */
    private function instruments(Tenant $tenant, bool $italian): array
    {
        $rows = [
            'caliper' => ['code' => 'QMC-CAL-001', 'name' => $italian ? 'Calibro digitale 0-150 mm' : 'Digitaler Messschieber 0-150 mm', 'unit' => 'mm', 'range_max' => 150, 'tolerance' => 0.02, 'last' => -185, 'due' => 180, 'status' => 'active'],
            'micrometer' => ['code' => 'QMC-MIC-002', 'name' => $italian ? 'Micrometro 0-25 mm' : 'Bügelmessschraube 0-25 mm', 'unit' => 'mm', 'range_max' => 25, 'tolerance' => 0.002, 'last' => -353, 'due' => 12, 'status' => 'active'],
            'torque' => ['code' => 'QMC-TRQ-003', 'name' => $italian ? 'Chiave dinamometrica 10-60 Nm' : 'Drehmomentschlüssel 10-60 Nm', 'unit' => 'Nm', 'range_max' => 60, 'tolerance' => 0.5, 'last' => -385, 'due' => -20, 'status' => 'active'],
            'gauge' => ['code' => 'QMC-PRS-004', 'name' => $italian ? 'Manometro di collaudo 0-10 bar' : 'Prüfmanometer 0-10 bar', 'unit' => 'bar', 'range_max' => 10, 'tolerance' => 0.05, 'last' => -400, 'due' => -35, 'status' => 'retired'],
        ];

        $ids = [];

        foreach ($rows as $role => $row) {
            $instrument = QmsInstrument::query()->firstOrCreate(['code' => $row['code']], [
                'tenant_id' => (string) $tenant->id,
                'name' => $row['name'],
                'serial_number' => 'SN-'.$row['code'],
                'location' => $italian ? 'Laboratorio metrologico' : 'Messlabor',
                'unit' => $row['unit'],
                'range_min' => 0,
                'range_max' => $row['range_max'],
                'tolerance' => $row['tolerance'],
                'calibration_interval_days' => 365,
                'status' => $row['status'],
                'last_calibrated_on' => now()->addDays($row['last'])->toDateString(),
                'next_due_on' => now()->addDays($row['due'])->toDateString(),
            ]);
            $ids[$role] = (string) $instrument->id;
        }

        return $ids;
    }

    private function qualityManagement(bool $italian, ?string $actorId, string $caliperId): void
    {
        $plans = app(InspectionPlanService::class);
        $inspections = app(InspectionService::class);
        $ncrs = app(NcrService::class);

        $incoming = $plans->activate($plans->create([
            'code' => self::Sentinel,
            'name' => $italian ? 'Accettazione barre in acciaio 42CrMo4' : 'Wareneingang Stahlstangen 42CrMo4',
            'scope' => 'incoming',
            'standards' => ['iso_9001' => true, 'iatf_16949' => false, 'gmp' => false],
            'sampling_method' => 'aql',
            'aql_level' => 'II / 1.0',
            'description' => $italian ? 'Controllo di accettazione delle barre rettificate in arrivo dai fornitori.' : 'Eingangsprüfung der geschliffenen Stangen aus der Lieferung.',
            'items' => [
                ['characteristic_code' => 'DIAM', 'name' => $italian ? 'Diametro esterno' : 'Aussendurchmesser', 'inspection_type' => 'quantitative', 'unit' => 'mm', 'nominal' => 20, 'lsl' => 19.95, 'usl' => 20.05, 'warning_margin_pct' => 10, 'severity' => 'major', 'instrument_type' => 'caliper'],
                ['characteristic_code' => 'HARD', 'name' => $italian ? 'Durezza' : 'Härte', 'inspection_type' => 'quantitative', 'unit' => 'HRC', 'nominal' => 60, 'lsl' => 58, 'usl' => 62, 'warning_margin_pct' => 10, 'severity' => 'major'],
                ['characteristic_code' => 'SURF', 'name' => $italian ? 'Aspetto superficiale' : 'Oberflächenbild', 'inspection_type' => 'qualitative', 'severity' => 'minor'],
                ['characteristic_code' => 'CRACK', 'name' => $italian ? 'Cricche visibili' : 'Sichtbare Risse', 'inspection_type' => 'attribute', 'max_defects' => 0, 'severity' => 'critical'],
            ],
        ], $actorId));

        $process = $plans->activate($plans->create([
            'code' => 'PROC-MILL-SHAFT',
            'name' => $italian ? 'Controllo in processo albero fresato' : 'Prozessprüfung gefräste Welle',
            'scope' => 'in_process',
            'standards' => ['iso_9001' => true, 'iatf_16949' => true],
            'sampling_method' => 'fixed',
            'sample_size' => 5,
            'items' => [
                ['characteristic_code' => 'BORE', 'name' => $italian ? 'Diametro alesaggio' : 'Bohrungsdurchmesser', 'inspection_type' => 'quantitative', 'unit' => 'mm', 'nominal' => 12, 'lsl' => 11.99, 'usl' => 12.01, 'severity' => 'critical', 'instrument_type' => 'micrometer'],
                ['characteristic_code' => 'RUNOUT', 'name' => $italian ? 'Oscillazione radiale' : 'Rundlauf', 'inspection_type' => 'quantitative', 'unit' => 'mm', 'nominal' => 0, 'usl' => 0.02, 'severity' => 'major'],
                ['characteristic_code' => 'BURR', 'name' => $italian ? 'Bave sugli spigoli' : 'Grate an den Kanten', 'inspection_type' => 'attribute', 'max_defects' => 2, 'severity' => 'minor'],
                ['characteristic_code' => 'MARK', 'name' => $italian ? 'Marcatura leggibile' : 'Lesbare Kennzeichnung', 'inspection_type' => 'qualitative', 'severity' => 'minor', 'is_mandatory' => false],
            ],
        ], $actorId));

        $final = $plans->activate($plans->create([
            'code' => 'FIN-GEARBOX',
            'name' => $italian ? 'Collaudo finale riduttore' : 'Endprüfung Getriebe',
            'scope' => 'final',
            'standards' => ['iso_9001' => true, 'gmp' => false],
            'sampling_method' => 'full',
            'items' => [
                ['characteristic_code' => 'TORQUE', 'name' => $italian ? 'Coppia di serraggio' : 'Anzugsmoment', 'inspection_type' => 'quantitative', 'unit' => 'Nm', 'nominal' => 40, 'lsl' => 35, 'usl' => 45, 'warning_margin_pct' => 10, 'severity' => 'major', 'instrument_type' => 'torque wrench'],
                ['characteristic_code' => 'NOISE', 'name' => $italian ? 'Rumorosità a vuoto' : 'Leerlaufgeräusch', 'inspection_type' => 'quantitative', 'unit' => 'dB(A)', 'usl' => 72, 'severity' => 'minor'],
                ['characteristic_code' => 'LEAK', 'name' => $italian ? 'Prova di tenuta olio' : 'Öldichtheitsprüfung', 'inspection_type' => 'qualitative', 'severity' => 'critical'],
                ['characteristic_code' => 'LABEL', 'name' => $italian ? 'Difetti di etichettatura' : 'Etikettierfehler', 'inspection_type' => 'attribute', 'max_defects' => 1, 'severity' => 'minor', 'is_mandatory' => false],
            ],
        ], $actorId));

        // Incoming lots: one passed, one rejected (the non-conformity opens by itself), one waiting.
        $passed = $inspections->start(['plan_id' => (string) $incoming->id, 'lot_number' => 'L-4415', 'reference_type' => 'supplier', 'reference_label' => 'Acciaierie Lombarde', 'quantity_inspected' => 32], $actorId);
        $inspections->recordResults($passed, [
            ['characteristic_code' => 'DIAM', 'measured_value' => 20.01],
            ['characteristic_code' => 'HARD', 'measured_value' => 60.2],
            ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'],
            ['characteristic_code' => 'CRACK', 'defect_count' => 0],
        ], $caliperId, $actorId);
        $inspections->complete($passed, ['quantity_rejected' => 0], $actorId, true);

        $rejected = $inspections->start(['plan_id' => (string) $incoming->id, 'lot_number' => 'L-4431', 'reference_type' => 'supplier', 'reference_label' => 'Acciaierie Lombarde', 'quantity_inspected' => 32], $actorId);
        $inspections->recordResults($rejected, [
            ['characteristic_code' => 'DIAM', 'measured_value' => 20.12],
            ['characteristic_code' => 'HARD', 'measured_value' => 59.1],
            ['characteristic_code' => 'SURF', 'qualitative_result' => 'pass'],
            ['characteristic_code' => 'CRACK', 'defect_count' => 0],
        ], $caliperId, $actorId);
        $completed = $inspections->complete($rejected, ['quantity_rejected' => 14, 'disposition_notes' => $italian ? 'Lotto fuori diametro: in quarantena.' : 'Los ausser Durchmessertoleranz: gesperrt.'], $actorId, true);

        $inspections->start(['plan_id' => (string) $incoming->id, 'lot_number' => 'L-4450', 'reference_type' => 'supplier', 'reference_label' => 'Acciaierie Lombarde', 'quantity_inspected' => 32], $actorId);

        // In process: a minor defect count over the limit approves with a reserve; the second shaft is fine.
        $reserve = $inspections->start(['plan_id' => (string) $process->id, 'lot_number' => 'OF-2210', 'reference_type' => 'production_order', 'reference_label' => 'OF-2210'], $actorId);
        $inspections->recordResults($reserve, [
            ['characteristic_code' => 'BORE', 'measured_value' => 12.002],
            ['characteristic_code' => 'RUNOUT', 'measured_value' => 0.012],
            ['characteristic_code' => 'BURR', 'defect_count' => 3],
        ], null, $actorId);
        $inspections->complete($reserve, [], $actorId, true);

        $clean = $inspections->start(['plan_id' => (string) $process->id, 'lot_number' => 'OF-2211', 'reference_type' => 'production_order', 'reference_label' => 'OF-2211'], $actorId);
        $inspections->recordResults($clean, [
            ['characteristic_code' => 'BORE', 'measured_value' => 12.0],
            ['characteristic_code' => 'RUNOUT', 'measured_value' => 0.004],
            ['characteristic_code' => 'BURR', 'defect_count' => 0],
        ], null, $actorId);
        $inspections->complete($clean, [], $actorId, true);

        // Final: one passed, one still being measured.
        $finalPassed = $inspections->start(['plan_id' => (string) $final->id, 'serial_number' => 'GB-100245'], $actorId);
        $inspections->recordResults($finalPassed, [
            ['characteristic_code' => 'TORQUE', 'measured_value' => 40.4],
            ['characteristic_code' => 'NOISE', 'measured_value' => 60.5],
            ['characteristic_code' => 'LEAK', 'qualitative_result' => 'pass'],
        ], null, $actorId);
        $inspections->complete($finalPassed, [], $actorId, true);

        $running = $inspections->start(['plan_id' => (string) $final->id, 'serial_number' => 'GB-100246'], $actorId);
        $inspections->recordResults($running, [['characteristic_code' => 'TORQUE', 'measured_value' => 35.4]], null, $actorId);

        // Non-conformities: the one of the rejected lot gets its costs and containment; two more come from the shop floor and a customer.
        $lotNcrId = (string) $completed->ncr_id;
        $ncrs->updateDetails($lotNcrId, [
            'defect_code' => 'DIAM-OOT', 'quantity_affected' => 32, 'quantity_defective' => 14, 'estimated_cost' => 2400, 'actual_cost' => 760, 'due_date' => now()->addDays(14)->toDateString(),
        ]);
        $ncrs->containment($lotNcrId, [
            'disposition' => 'return_to_supplier',
            'action' => $italian ? 'Lotto L-4431 bloccato a magazzino e reso al fornitore con richiesta di azione correttiva.' : 'Los L-4431 im Lager gesperrt und mit Reklamation an den Lieferanten zurückgesandt.',
        ]);

        $ncrs->create([
            'title' => $italian ? 'Rugosità fuori specifica su albero fresato' : 'Rauheit ausser Spezifikation an gefräster Welle',
            'description' => $italian ? 'Ra misurata 1,9 µm contro 1,6 µm massimi sul 10% dei pezzi della commessa OF-2198.' : 'Gemessenes Ra 1,9 µm statt maximal 1,6 µm bei 10 % der Teile des Auftrags OF-2198.',
            'source' => 'manufacturing', 'severity' => 'major', 'lot_number' => 'OF-2198', 'quantity_affected' => 120, 'quantity_defective' => 12, 'defect_code' => 'SURF-RA',
            'estimated_cost' => 1850, 'actual_cost' => 640, 'due_date' => now()->addDays(10)->toDateString(), 'extended_status' => 'open',
        ], $actorId);

        $ncrs->create([
            'title' => $italian ? 'Imballo danneggiato in consegna' : 'Verpackungsschaden bei der Lieferung',
            'description' => $italian ? 'Reclamo cliente: 3 casse con angoli schiacciati.' : 'Kundenreklamation: 3 Kisten mit eingedrückten Ecken.',
            'source' => 'customer_complaint', 'severity' => 'minor', 'lot_number' => 'SP-0912', 'quantity_affected' => 3, 'quantity_defective' => 3, 'estimated_cost' => 180,
            'due_date' => now()->addDays(21)->toDateString(), 'extended_status' => 'draft',
        ], $actorId);

        if ($actorId !== null) {
            $this->eightD($italian, $actorId, $lotNcrId);
        }
    }

    /**
     * Two 8D reports: the one of the rejected lot at D5 with D1-D4 complete and a corrective action open, and a standalone audit report at D3.
     */
    private function eightD(bool $italian, string $actorId, string $ncrId): void
    {
        $service = app(EightDService::class);
        $ncrs = app(NcrService::class);

        $report = $ncrs->escalateToEightD($ncrId, ['target_date' => now()->addDays(28)->toDateString(), 'kind' => 'both'], $actorId);

        $service->saveDiscipline($report, 1, ['leader_id' => $actorId, 'members' => [['user_id' => $actorId, 'role' => $italian ? 'Responsabile qualità' : 'Qualitätsleiter']]]);
        $report = $service->advance($service->find((string) $report->id), true);

        $service->saveDiscipline($report, 2, [
            'what' => $italian ? 'Barre con diametro 20,12 mm contro 20,05 mm massimi' : 'Stangen mit 20,12 mm statt maximal 20,05 mm',
            'where' => $italian ? 'Accettazione merci, lotto L-4431' : 'Wareneingang, Los L-4431',
            'when' => now()->subDays(3)->toDateString(),
            'how' => $italian ? 'Rilevato in accettazione AQL II con calibro tarato' : 'In der AQL-II-Eingangsprüfung mit kalibriertem Messschieber festgestellt',
            'how_many' => $italian ? '14 barre su 32 controllate' : '14 von 32 geprüften Stangen',
        ]);
        $report = $service->advance($service->find((string) $report->id), true);

        $service->saveDiscipline($report, 3, [
            'actions' => [['description' => $italian ? 'Lotto bloccato e reso al fornitore, ricontrollo del magazzino' : 'Los gesperrt und zurückgesandt, Lagerbestand nachgeprüft', 'responsible_id' => $actorId, 'due_date' => now()->toDateString(), 'done' => true]],
            'effectiveness_verified' => true,
            'verified_at' => now()->toDateString(),
        ]);
        $report = $service->advance($service->find((string) $report->id), true);

        $service->saveDiscipline($report, 4, [
            'why_chain' => [
                $italian ? 'Il diametro è fuori tolleranza per usura della mola' : 'Der Durchmesser ist wegen Scheibenverschleiss ausser Toleranz',
                $italian ? 'Il fornitore non ha sostituito la mola al limite di usura' : 'Der Lieferant hat die Scheibe nicht an der Verschleissgrenze gewechselt',
                $italian ? 'Il piano di controllo del fornitore non prevede la misura a fine rettifica' : 'Der Prüfplan des Lieferanten sieht keine Messung nach dem Schleifen vor',
            ],
            'ishikawa' => ['machine' => [$italian ? 'Mola usurata' : 'Verschlissene Schleifscheibe'], 'method' => [$italian ? 'Controllo finale assente' : 'Endkontrolle fehlt'], 'measurement' => [$italian ? 'Nessun campionamento a fine ciclo' : 'Keine Stichprobe am Zyklusende']],
            'escape_point' => $italian ? 'Il controllo in uscita del fornitore non rileva il diametro' : 'Die Ausgangskontrolle des Lieferanten erfasst den Durchmesser nicht',
        ]);
        $report = $service->advance($service->find((string) $report->id), true);

        $service->addAction($report, [
            'discipline' => 5, 'type' => 'corrective', 'assignee_id' => $actorId, 'target_date' => now()->addDays(21)->toDateString(),
            'title' => $italian ? 'Richiedere al fornitore il controllo del diametro a fine rettifica' : 'Vom Lieferanten die Durchmesserkontrolle nach dem Schleifen verlangen',
            'description' => $italian ? 'Aggiornare il piano di controllo del fornitore con misura ogni 50 pezzi.' : 'Prüfplan des Lieferanten um eine Messung alle 50 Teile erweitern.',
        ], $actorId);

        $audit = $service->create([
            'origin' => 'audit', 'kind' => 'preventive', 'leader_id' => $actorId, 'target_date' => now()->addDays(40)->toDateString(),
            'title' => $italian ? 'Audit ISO 9001: gestione degli strumenti di misura' : 'ISO-9001-Audit: Verwaltung der Messmittel',
        ], $actorId);
        $audit = $service->advance($service->find((string) $audit->id), true);
        $service->saveDiscipline($audit, 2, [
            'what' => $italian ? 'Strumenti utilizzati oltre la scadenza di taratura' : 'Messmittel über das Kalibrierdatum hinaus verwendet',
            'where' => $italian ? 'Laboratorio metrologico' : 'Messlabor',
            'how_many' => $italian ? '2 strumenti su 4' : '2 von 4 Messmitteln',
        ]);
        $audit = $service->advance($service->find((string) $audit->id), true);
        $service->saveDiscipline($audit, 3, ['actions' => [['description' => $italian ? 'Strumenti scaduti ritirati e segnalati nello scadenzario' : 'Abgelaufene Messmittel eingezogen und im Terminplan markiert', 'responsible_id' => $actorId, 'done' => false]]]);
    }

    private function maintenance(Tenant $tenant, bool $italian, ?string $actorId): void
    {
        $assets = app(PlantAssetService::class);
        $plans = app(MaintenancePlanService::class);
        $conditions = app(ConditionMonitoringService::class);
        $workOrders = app(WorkOrderService::class);

        $category = $this->category($tenant, $italian);

        $site = $this->asset($tenant, $category, 'QMC-SITE-01', $italian ? 'Stabilimento di Brescia' : 'Werk Brescia', null);
        $line = $this->asset($tenant, $category, 'QMC-LINE-01', $italian ? 'Linea lavorazioni meccaniche' : 'Linie mechanische Bearbeitung', $site);
        $cnc = $this->asset($tenant, $category, 'QMC-MCH-01', $italian ? 'Centro di lavoro CNC a 5 assi' : '5-Achs-CNC-Bearbeitungszentrum', $line);
        $spindle = $this->asset($tenant, $category, 'QMC-SUB-01', $italian ? 'Mandrino elettrico 24.000 giri/min' : 'Motorspindel 24.000 U/min', $cnc);
        $press = $this->asset($tenant, $category, 'QMC-MCH-02', $italian ? 'Pressa idraulica 250 t' : 'Hydraulikpresse 250 t', $line);
        $hydraulics = $this->asset($tenant, $category, 'QMC-SUB-02', $italian ? 'Gruppo idraulico di potenza' : 'Hydraulik-Kraftaggregat', $press);

        $profiles = [
            [$site, 'medium', 'site', null, null], [$line, 'high', 'line', null, null],
            [$cnc, 'critical', 'machine', 'DMG MORI', 'DMU 50'], [$spindle, 'critical', 'sub_assembly', 'Fischer', 'MFW-1224'],
            [$press, 'high', 'machine', 'Schuler', 'PH-250'], [$hydraulics, 'high', 'sub_assembly', 'Bosch Rexroth', 'ABPAC'],
        ];

        foreach ($profiles as [$assetId, $criticality, $node, $manufacturer, $model]) {
            $assets->saveProfile($assetId, ['criticality' => $criticality, 'node_type' => $node, 'manufacturer' => $manufacturer, 'model' => $model]);
        }

        $assets->recordMeter($cnc, ['operating_hours' => 4210.5, 'cycle_count' => 182000, 'read_at' => now()->subDays(2)->toDateTimeString()], $actorId);
        $assets->recordMeter($press, ['operating_hours' => 2860, 'cycle_count' => 96500, 'read_at' => now()->subDays(2)->toDateTimeString()], $actorId);

        $monthly = $plans->create([
            'asset_id' => $cnc, 'name' => $italian ? 'Lubrificazione e controllo mensile del mandrino' : 'Monatliche Schmierung und Prüfung der Spindel', 'strategy' => 'preventive',
            'recurrence_unit' => 'monthly', 'recurrence_interval' => 1, 'next_due_date' => now()->addDays(5)->toDateString(), 'estimated_duration_hours' => 2, 'estimated_cost' => 120,
            'required_skills' => ['meccanico CNC'],
            'checklist' => [
                ['title' => $italian ? 'Controllare il livello del lubrificante' : 'Schmiermittelstand prüfen', 'required' => true],
                ['title' => $italian ? 'Verificare il serraggio del cono utensile' : 'Werkzeugkegel-Spannkraft prüfen', 'required' => true],
                ['title' => $italian ? 'Annotare osservazioni' : 'Bemerkungen notieren', 'required' => false],
            ],
        ], $actorId)->plan;

        $quarterly = $plans->create([
            'asset_id' => $press, 'name' => $italian ? 'Ispezione trimestrale della pressa' : 'Vierteljährliche Inspektion der Presse', 'strategy' => 'preventive',
            'recurrence_unit' => 'quarterly', 'recurrence_interval' => 1, 'next_due_date' => now()->addDays(40)->toDateString(), 'loto_required' => true,
            'safety_instructions' => $italian ? 'Applicare il LOTO e scaricare la pressione idraulica prima di intervenire.' : 'LOTO anwenden und den Hydraulikdruck vor dem Eingriff ablassen.',
            'checklist' => [['title' => $italian ? 'Scaricare il circuito idraulico' : 'Hydraulikkreis entlasten', 'required' => true], ['title' => $italian ? 'Ispezionare le guarnizioni dei cilindri' : 'Zylinderdichtungen inspizieren', 'required' => true]],
        ], $actorId)->plan;

        $meterPlan = $plans->create([
            'asset_id' => $cnc, 'name' => $italian ? 'Cambio olio ogni 500 ore' : 'Ölwechsel alle 500 Stunden', 'strategy' => 'preventive', 'trigger_type' => 'meter',
            'meter_code' => 'hours', 'meter_interval_units' => 500, 'recurrence_unit' => 'yearly', 'recurrence_interval' => 1, 'estimated_cost' => 260,
            'checklist' => [['title' => $italian ? 'Sostituire l’olio e il filtro' : 'Öl und Filter wechseln', 'required' => true]],
        ], $actorId)->plan;

        $predictive = $plans->create([
            'asset_id' => $spindle, 'name' => $italian ? 'Analisi vibrazionale del mandrino' : 'Schwingungsanalyse der Spindel', 'strategy' => 'predictive',
            'recurrence_unit' => 'monthly', 'recurrence_interval' => 3, 'next_due_date' => now()->addDays(80)->toDateString(),
            'checklist' => [['title' => $italian ? 'Acquisire lo spettro di vibrazione' : 'Schwingungsspektrum aufnehmen', 'required' => true], ['title' => $italian ? 'Valutare i cuscinetti' : 'Lager beurteilen', 'required' => true]],
        ], $actorId)->plan;

        $plans->create([
            'asset_id' => $press, 'name' => $italian ? 'Controllo settimanale delle protezioni' : 'Wöchentliche Prüfung der Schutzeinrichtungen', 'strategy' => 'preventive',
            'recurrence_unit' => 'weekly', 'recurrence_interval' => 1, 'next_due_date' => now()->subDays(4)->toDateString(),
            'checklist' => [['title' => $italian ? 'Provare i pulsanti di emergenza' : 'Not-Aus-Taster prüfen', 'required' => true]],
        ], $actorId);

        // Condition monitoring: the spindle reaches critical (predictive work order), the hydraulics stay in warning.
        $vibration = $conditions->createRule([
            'asset_id' => $spindle, 'name' => $italian ? 'Vibrazione mandrino' : 'Spindelschwingung', 'parameter_code' => 'vib_rms', 'unit' => 'mm/s', 'direction' => 'above',
            'warning_threshold' => 4.5, 'critical_threshold' => 7.1, 'plan_id' => (string) $predictive->id, 'auto_work_order' => true, 'cooldown_hours' => 72,
        ]);
        $temperature = $conditions->createRule([
            'asset_id' => $hydraulics, 'name' => $italian ? 'Temperatura olio idraulico' : 'Hydrauliköltemperatur', 'parameter_code' => 'oil_temp', 'unit' => '°C', 'direction' => 'above',
            'warning_threshold' => 65, 'critical_threshold' => 80, 'auto_work_order' => false,
        ]);

        foreach ([[2.1, 6], [3.4, 5], [5.2, 3], [7.6, 1]] as [$value, $daysAgo]) {
            $conditions->record([['rule_id' => (string) $vibration->id, 'value' => $value, 'read_at' => now()->subDays($daysAgo)->toDateTimeString(), 'source' => 'sensor']], $actorId);
        }

        foreach ([[58, 4], [61.5, 2], [67, 0]] as [$value, $daysAgo]) {
            $conditions->record([['rule_id' => (string) $temperature->id, 'value' => $value, 'read_at' => now()->subDays($daysAgo)->toDateTimeString(), 'source' => 'sensor']], $actorId);
        }

        // Work orders in every status.
        $technicians = $actorId === null ? [] : [$actorId];

        $workOrders->create(['asset_id' => $line, 'kind' => 'preventive', 'draft' => true, 'title' => $italian ? 'Revisione del quadro elettrico di linea (bozza)' : 'Revision des Linienschaltschranks (Entwurf)', 'scheduled_date' => now()->addDays(25)->toDateString(), 'priority' => 'low'], $actorId);

        $plans->generateWorkOrder((string) $monthly->id, [], $actorId);

        $running = $workOrders->create([
            'asset_id' => $press, 'kind' => 'preventive', 'plan_id' => (string) $quarterly->id, 'title' => $italian ? 'Ispezione trimestrale della pressa' : 'Vierteljährliche Inspektion der Presse',
            'scheduled_date' => now()->toDateString(), 'technician_ids' => $technicians,
        ], $actorId);
        $workOrders->start((string) $running->workOrder->id, ['stops_asset' => true], $actorId);

        $waiting = $workOrders->create([
            'asset_id' => $hydraulics, 'kind' => 'corrective', 'title' => $italian ? 'Sostituzione della pompa idraulica' : 'Austausch der Hydraulikpumpe', 'priority' => 'high',
            'symptom' => $italian ? 'Calo di pressione sotto carico' : 'Druckabfall unter Last', 'failure_code' => 'HYD-PUMP', 'technician_ids' => $technicians,
            'tasks' => [['title' => $italian ? 'Scollegare e smontare la pompa' : 'Pumpe abklemmen und ausbauen'], ['title' => $italian ? 'Montare la pompa nuova' : 'Neue Pumpe einbauen']],
        ], $actorId);
        $workOrders->start((string) $waiting->workOrder->id, [], $actorId);
        $workOrders->waitForParts((string) $waiting->workOrder->id);

        // A preventive work order of the meter plan, completed with the meter reading, and one verified.
        $meterWorkOrderId = $plans->generateWorkOrder((string) $meterPlan->id, ['scheduled_date' => now()->subDays(1)->toDateString()], $actorId);
        $this->doTasks($workOrders, $meterWorkOrderId, $actorId);
        $workOrders->start($meterWorkOrderId, ['stops_asset' => false], $actorId);
        $assets->recordMeter($cnc, ['operating_hours' => 4290], $actorId);
        $workOrders->complete($meterWorkOrderId, ['meter_reading' => 4290, 'labor_cost' => 90, 'parts_cost' => 140, 'downtime_hours' => 0, 'resolution_notes' => $italian ? 'Olio e filtro sostituiti.' : 'Öl und Filter gewechselt.'], $actorId);

        $verified = $workOrders->create([
            'asset_id' => $cnc, 'kind' => 'calibration', 'title' => $italian ? 'Taratura geometrica del centro di lavoro' : 'Geometrische Kalibrierung des Bearbeitungszentrums', 'scheduled_date' => now()->subDays(6)->toDateString(),
            'tasks' => [['title' => $italian ? 'Verifica con ballbar' : 'Prüfung mit Ballbar'], ['title' => $italian ? 'Compensazione degli assi' : 'Achskompensation']],
        ], $actorId);
        $verifiedId = (string) $verified->workOrder->id;
        $this->doTasks($workOrders, $verifiedId, $actorId);
        $workOrders->start($verifiedId, ['stops_asset' => false], $actorId);
        $workOrders->complete($verifiedId, ['labor_cost' => 320, 'external_service_cost' => 450, 'downtime_hours' => 0, 'resolution_notes' => $italian ? 'Errore geometrico entro 4 µm.' : 'Geometriefehler innerhalb von 4 µm.'], $actorId);
        $workOrders->verify($verifiedId, $actorId);

        $cancelled = $workOrders->create(['asset_id' => $line, 'kind' => 'corrective', 'title' => $italian ? 'Sostituzione della cuffia (annullata)' : 'Austausch der Haube (storniert)', 'priority' => 'low'], $actorId);
        $workOrders->cancel((string) $cancelled->workOrder->id, $italian ? 'Richiesta duplicata.' : 'Doppelte Anforderung.', $actorId);

        // A breakdown of the press with downtime and its repair.
        $breakdown = $workOrders->create([
            'asset_id' => $press, 'kind' => 'breakdown', 'title' => $italian ? 'Arresto pressa per perdita d’olio' : 'Pressenstillstand wegen Ölleckage', 'symptom' => $italian ? 'Perdita d’olio dal cilindro principale' : 'Ölverlust am Hauptzylinder',
            'technician_ids' => $technicians,
        ], $actorId);
        $breakdownId = (string) $breakdown->workOrder->id;
        $workOrders->start($breakdownId, [], $actorId);
        $workOrders->logDowntime($breakdownId, 95);
        $workOrders->complete($breakdownId, [
            'downtime_hours' => 2.5, 'labor_cost' => 180, 'parts_cost' => 95, 'cause' => $italian ? 'Guarnizione del cilindro usurata' : 'Zylinderdichtung verschlissen',
            'remedy' => $italian ? 'Guarnizione sostituita e prova di tenuta' : 'Dichtung ersetzt und Dichtheitsprüfung durchgeführt', 'failure_code' => 'HYD-SEAL',
        ], $actorId);
    }

    /**
     * Marks every task of a work order as done.
     */
    private function doTasks(WorkOrderService $workOrders, string $workOrderId, ?string $actorId): void
    {
        WorkOrderTask::query()->where('work_order_id', $workOrderId)->where('is_done', false)->get()->each(
            static fn (WorkOrderTask $task) => $workOrders->toggleTask($workOrderId, (string) $task->id, null, $actorId),
        );
    }

    private function category(Tenant $tenant, bool $italian): AssetCategory
    {
        $existing = AssetCategory::query()->where('code', 'MACHINERY')->first() ?? AssetCategory::query()->first();

        if ($existing instanceof AssetCategory) {
            return $existing;
        }

        return AssetCategory::query()->create([
            'tenant_id' => (string) $tenant->id, 'code' => 'MACHINERY', 'name' => $italian ? 'Impianti e macchinari' : 'Technische Anlagen und Maschinen', 'asset_type' => 'tangible',
            'depreciation_method' => 'straight_line', 'useful_life_years' => 8, 'useful_life_months' => 96, 'statutory_rate_percent' => 12.5, 'salvage_value_percent' => 5,
            'gl_asset_account_code' => '1600', 'gl_accumulated_depreciation_code' => '1650', 'gl_depreciation_expense_code' => '6400', 'gl_impairment_account_code' => '6450',
            'gl_revaluation_reserve_code' => '3300', 'gl_disposal_gain_loss_code' => '7500', 'gl_clearing_account_code' => '2150', 'is_depreciable' => true, 'is_active' => true,
        ]);
    }

    /**
     * Creates (or finds) a plant asset in service and returns its id.
     */
    private function asset(Tenant $tenant, AssetCategory $category, string $number, string $name, ?string $parentId): string
    {
        $cost = 120000.0;

        $asset = FixedAsset::query()->firstOrCreate(['asset_number' => $number], [
            'tenant_id' => (string) $tenant->id, 'company_id' => (string) $tenant->id, 'category_id' => (string) $category->id, 'parent_asset_id' => $parentId,
            'barcode_tag' => 'TAG-'.$number, 'serial_number' => 'SN-'.$number, 'name' => $name, 'status' => 'in_service', 'condition' => 'good', 'acquisition_type' => 'purchase',
            'acquisition_date' => now()->subYears(2)->toDateString(), 'capitalization_date' => now()->subYears(2)->toDateString(), 'in_service_date' => now()->subYears(2)->toDateString(),
            'currency' => 'EUR', 'acquisition_cost' => $cost, 'capitalized_cost' => $cost, 'salvage_value' => 6000, 'depreciable_base' => $cost - 6000, 'accumulated_depreciation' => 0,
            'impairment_loss_total' => 0, 'revaluation_surplus_total' => 0, 'carrying_amount' => $cost, 'replacement_cost' => $cost, 'depreciation_method' => 'straight_line',
            'useful_life_years' => 8, 'useful_life_months' => 96, 'depreciation_rate_percent' => 12.5, 'total_expected_units' => 10000, 'consumed_units' => 0, 'is_depreciable' => true,
            'is_fully_depreciated' => false, 'approval_status' => 'approved', 'is_locked' => false, 'specifications' => ['source' => 'qmc_demo'],
        ]);

        return (string) $asset->id;
    }
}
