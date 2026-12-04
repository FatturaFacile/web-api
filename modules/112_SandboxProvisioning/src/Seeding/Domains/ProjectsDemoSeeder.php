<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;

/**
 * Projects of the demo company.
 *
 * Swiss company: professional services automation (PSA) projects for industrial customers, a time and materials contract and fixed price ones billed by
 * milestone, with the timesheets of the engineers and the tasks.
 * Italian company: the commesse. Each public body is served under a contract with its CIG and CUP codes (carried on its invoices and in the e-invoice reference
 * block) and billed by SAL (stato avanzamento lavori) with a guarantee retention; a private builder has a commessa billed by SAL as well. Existing invoices
 * of the customer are linked to the milestones and SAL certificates they bill, so the sales ledger and the project ledger tell the same story.
 */
final class ProjectsDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'projects';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ch = $context->isSwiss();
        $tenantId = $context->tenantId();
        $customers = (array) $context->get('customers', []);
        $invoices = (array) $context->get('sales.invoices', []);
        $manager = $context->personaUserId('CEO') ?? (string) DB::table('tenant_user')->where('tenant_id', $tenantId)->value('user_id');
        $engineer = $context->personaUserId('Employee') ?? $manager;

        $selected = $ch
            ? array_slice(array_values(array_filter($customers, static fn (array $c): bool => $c['tag'] === 'industry' && $c['country'] === 'CH')), 0, 4)
            : array_values(array_filter($customers, static fn (array $c): bool => in_array($c['tag'], ['pa', 'builder'], true)));
        if (! $ch) {
            $selected[] = array_values(array_filter($customers, static fn (array $c): bool => $c['tag'] === 'industry'))[0];
        }

        $projectRows = [];
        $phaseTaskRows = [];
        $milestoneRows = [];
        $timesheetRows = [];
        $contractRows = [];
        $salRows = [];
        $invoiceUpdates = [];
        $paInvoices = [];

        foreach ($selected as $i => $customer) {
            $n = $i + 1;
            $projectId = $context->id('project-'.$n);
            $isPa = (bool) $customer['is_pa'];
            $isSal = ! $ch && ($isPa || $customer['tag'] === 'builder');
            $startDate = $context->historyStart()->addMonths($i % 3)->addDays($i * 3);
            $endDate = $startDate->addMonths(10 + $i % 3);
            $ownInvoices = array_values(array_filter($invoices, static fn (array $d): bool => $d['kind'] === 'invoice' && $d['customer']['id'] === $customer['id']));
            usort($ownInvoices, static fn (array $a, array $b): int => $a['date'] <=> $b['date']);
            $billedNet = array_sum(array_map(static fn (array $d): float => (float) $d['net'], $ownInvoices));
            $contractValue = $ch ? [180_000, 96_000, 140_000, 72_000][$i % 4] : max(50_000, (int) (round($billedNet * 1.4 / 1000) * 1000));
            $cig = $isPa || $isSal ? self::cig($customer['id']) : null;
            $cup = $isPa || $isSal ? self::cup($customer['id']) : null;
            $timeAndMaterials = $ch && $i === 0;


            $number = sprintf('%s-%d-%03d', $ch ? 'PRJ' : 'COM', (int) $context->anchorDate->format('Y'), $n);
            $name = $ch
                ? ['Automazione linea di assemblaggio', 'Ottimizzazione processo di tornitura', 'Sviluppo componenti per dispositivi medicali', 'Prototipazione serie pilota'][$i % 4].' - '.$customer['name']
                : ($isPa ? 'Fornitura e posa carpenteria metallica - '.$customer['name'] : ($customer['tag'] === 'builder' ? 'Strutture in acciaio per cantiere - '.$customer['name'] : 'Commessa lavorazioni meccaniche - '.$customer['name']));

            $progress = min(100, (int) round(100 * $context->historyStart()->diffInDays($context->anchorDate) / max(1, $startDate->diffInDays($endDate))) - 5 * $i);
            $progress = max(15, min(95, $progress));

            $projectRows[] = [
                'id' => $projectId,
                'tenant_id' => $tenantId,
                'cost_center_id' => $context->get($ch ? 'cost_center.PSA' : 'cost_center.COMM'),
                'contact_id' => $customer['id'],
                'project_number' => $number,
                'name' => $name,
                'description' => $name.($isPa ? ' (appalto pubblico, fatturazione a SAL)' : ''),
                'project_type' => $timeAndMaterials ? 'time_and_materials' : 'fixed_price',
                'status' => 'active',
                'billing_method' => $timeAndMaterials ? 'time_and_materials' : ($isSal ? 'sal_progress' : 'milestone'),
                'planned_start_date' => $startDate->toDateString(),
                'planned_end_date' => $endDate->toDateString(),
                'actual_start_date' => $startDate->toDateString(),
                'project_manager_user_id' => $manager,
                'currency' => $customer['currency'],
                'contract_value' => $contractValue,
                'progress_percentage' => $progress,
                'health_status' => ['green', 'green', 'yellow'][$i % 3],
                'cup_code' => $cup,
                'cig_code' => $cig,
                'sdi_reference_block' => 'contract',
                'planned_hours' => $timeAndMaterials ? 1200 : 900,
                'planned_cost' => round($contractValue * 0.72, 2),
                'planned_revenue' => $contractValue,
                'sector_type' => $isSal ? 'construction' : 'general',
                'target_margin_percent' => 28,
            ];

            foreach (['Analisi e progettazione', 'Esecuzione e produzione', 'Collaudo e consegna'] as $t => $title) {
                $phaseTaskRows[] = [
                    'id' => $context->id('project-task-'.$n.'-'.($t + 1)),
                    'tenant_id' => $tenantId,
                    'project_id' => $projectId,
                    'task_number' => $number.'-T'.($t + 1),
                    'title' => $title,
                    'status' => $t === 0 ? 'done' : ($t === 1 ? 'in_progress' : 'backlog'),
                    'priority' => 'medium',
                    'planned_start_date' => $startDate->addMonths($t * 3)->toDateString(),
                    'planned_end_date' => $startDate->addMonths($t * 3 + 3)->toDateString(),
                    'estimated_hours' => 280,
                    'actual_hours' => $t === 0 ? 290 : ($t === 1 ? 160 : 0),
                    'progress_percentage' => $t === 0 ? 100 : ($t === 1 ? 55 : 0),
                    'wbs_code' => '1.'.($t + 1),
                    'sort_order' => $t,
                ];
            }

            // Milestones and the invoices they bill
            $milestoneCount = $timeAndMaterials ? 0 : ($isSal ? count($ownInvoices) : min(4, max(1, count($ownInvoices))));
            $cumulative = 0.0;
            for ($m = 0; $m < $milestoneCount; $m++) {
                $invoice = $ownInvoices[$m] ?? null;
                $percent = round(100 / $milestoneCount, 2);
                $amount = round($contractValue * $percent / 100, 2);
                $milestoneId = $context->id('project-milestone-'.$n.'-'.($m + 1));
                $date = $invoice !== null ? $invoice['date'] : $startDate->addMonths(3 * ($m + 1));
                $billed = $invoice !== null && $invoice['date'] <= $context->anchorDate;
                $milestoneRows[] = [
                    'id' => $milestoneId,
                    'tenant_id' => $tenantId,
                    'project_id' => $projectId,
                    'name' => $isSal ? 'SAL n. '.($m + 1) : 'Milestone '.($m + 1).': '.['Progetto approvato', 'Prototipo consegnato', 'Collaudo superato', 'Consegna finale'][$m],
                    'milestone_date' => $date->toDateString(),
                    'billing_percentage' => $percent,
                    'billing_amount' => $amount,
                    'is_completed' => $billed,
                    'completed_at' => $billed ? $date->setTime(12, 0)->toDateTimeString() : null,
                    'is_billed' => $billed,
                    'invoice_id' => $billed ? $invoice['id'] : null,
                    'billed_at' => $billed ? $date->setTime(15, 0)->toDateTimeString() : null,
                ];
                if ($billed) {
                    $invoiceUpdates[$invoice['id']] = ['project_id' => $projectId, 'project_milestone_id' => $milestoneId];
                }

                if ($isSal && $invoice !== null) {
                    $previous = $cumulative;
                    $cumulative = round($previous + (float) $invoice['net'], 2);
                    $retention = round((float) $invoice['net'] * 0.005, 2);
                    $salRows[] = [
                        'id' => $context->id('project-sal-'.$n.'-'.($m + 1)),
                        'tenant_id' => $tenantId,
                        'project_id' => $projectId,
                        'billing_contract_id' => $context->id('project-contract-'.$n),
                        'sal_number' => $m + 1,
                        'period_start_date' => ($m === 0 ? $startDate : $ownInvoices[$m - 1]['date']->addDay())->toDateString(),
                        'period_end_date' => $invoice['date']->toDateString(),
                        'previous_completion_percent' => round(100 * $previous / $contractValue, 4),
                        'cumulative_completion_percent' => round(100 * $cumulative / $contractValue, 4),
                        'cumulative_gross_earned_value' => $cumulative,
                        'previous_sal_cumulative_billed' => $previous,
                        'current_period_gross_sal' => (float) $invoice['net'],
                        'guarantee_retention_withheld' => $retention,
                        'invoice_amount' => (float) $invoice['net'],
                        'net_billable_amount' => round((float) $invoice['net'] - $retention, 2),
                        'status' => $billed ? 'invoiced' : 'approved',
                        'customer_approved_at' => $invoice['date']->subDays(3)->setTime(10, 0)->toDateTimeString(),
                        'sales_invoice_id' => $billed ? $invoice['id'] : null,
                        'notes' => 'SAL n. '.($m + 1).' - CIG '.$cig.' CUP '.$cup,
                    ];
                }
            }

            if (! $ch) {
                $contractRows[] = [
                    'id' => $context->id('project-contract-'.$n),
                    'tenant_id' => $tenantId,
                    'project_id' => $projectId,
                    'customer_id' => $customer['id'],
                    'billing_model' => 'sal_progress',
                    'fiscal_jurisdiction' => 'IT',
                    'currency_code' => 'EUR',
                    'contract_total_value' => $contractValue,
                    'retention_guarantee_percent' => 0.5,
                    'retention_release_rule' => 'manual',
                    'cig' => $cig,
                    'cup' => $cup,
                    'contract_reference' => 'Contratto rep. '.(100 + $n).'/'.$startDate->format('Y'),
                    'contract_date' => $startDate->subDays(20)->toDateString(),
                    'billing_status' => 'active',
                ];
                if ($isPa) {
                    foreach ($ownInvoices as $inv) {
                        $paInvoices[$inv['id']] = ['cig' => $cig, 'cup' => $cup, 'ref' => 'Contratto rep. '.(100 + $n).'/'.$startDate->format('Y'), 'date' => $startDate->subDays(20)->toDateString(), 'project' => $projectId];
                    }
                }
            }

            // Timesheets (Swiss PSA projects, and the commesse of the Italian company)
            $hoursTotal = 0.0;
            $day = $startDate;
            while ($day <= $context->anchorDate) {
                if ($day->isWeekday() && ($day->dayOfWeek + $i) % 4 === 0) {
                    $hours = [4.0, 6.0, 7.5, 8.0][($day->day + $i) % 4];
                    $costRate = $ch ? 62.0 : 28.0;
                    $chargeRate = $ch ? 135.0 : 58.0;
                    $hoursTotal += $hours;
                    $timesheetRows[] = [
                        'id' => $context->id('timesheet-'.$n.'-'.$day->toDateString()),
                        'tenant_id' => $tenantId,
                        'project_id' => $projectId,
                        'project_task_id' => $context->id('project-task-'.$n.'-'.($day < $startDate->addMonths(3) ? 1 : 2)),
                        'user_id' => $engineer,
                        'work_date' => $day->toDateString(),
                        'hours_worked' => $hours,
                        'is_billable' => true,
                        'cost_rate' => $costRate,
                        'charge_rate' => $chargeRate,
                        'total_cost' => round($hours * $costRate, 2),
                        'total_charge' => round($hours * $chargeRate, 2),
                        'status' => 'approved',
                        'approved_by' => $manager,
                        'approved_at' => $day->addDays(2)->setTime(9, 0)->toDateTimeString(),
                        'work_summary' => $ch ? 'Progettazione CAM e supporto al cliente' : 'Lavorazioni e controllo avanzamento commessa',
                        'role' => 'Ingegnere',
                        'submitted_at' => $day->setTime(18, 0)->toDateTimeString(),
                        'approval_status' => 'Approved',
                        'pm_approved_by' => $manager,
                        'pm_approved_at' => $day->addDays(2)->setTime(9, 0)->toDateTimeString(),
                        'billing_status' => $day < $context->anchorDate->subMonths(2) ? 'Billed' : 'Unbilled',
                    ];
                }
                $day = $day->addDay();
            }
            $projectRows[count($projectRows) - 1]['actual_hours'] = $hoursTotal;
            $projectRows[count($projectRows) - 1]['actual_cost'] = round($hoursTotal * ($ch ? 62.0 : 28.0), 2);
        }

        $rows = DemoDb::insert($context, 'projects', $projectRows)
            + DemoDb::insert($context, 'project_tasks', $phaseTaskRows)
            + DemoDb::insert($context, 'project_milestones', $milestoneRows)
            + DemoDb::insert($context, 'project_billing_contracts', $contractRows)
            + DemoDb::insert($context, 'project_sal_certificates', $salRows)
            + DemoDb::insert($context, 'project_timesheets', $timesheetRows);

        foreach ($invoiceUpdates as $invoiceId => $fields) {
            DB::table('invoices')->where('id', $invoiceId)->update($fields);
        }
        foreach ($paInvoices as $invoiceId => $pa) {
            DB::table('invoices')->where('id', $invoiceId)->update([
                'pa_cig' => $pa['cig'],
                'pa_cup' => $pa['cup'],
                'pa_reference_block' => 'contract',
                'pa_reference_id' => $pa['ref'],
                'pa_reference_date' => $pa['date'],
                'project_id' => $pa['project'],
            ]);
        }
        $context->put('projects.count', count($projectRows));
        $context->put('projects.pa_invoices', count($paInvoices));

        return $rows;
    }

    /**
     * A ten character CIG (tender identification code) derived from a stable key.
     */
    public static function cig(string $key): string
    {
        return strtoupper('Z'.substr(md5('cig'.$key), 0, 9));
    }

    /**
     * A fifteen character CUP (project unique code): "J" and fourteen alphanumeric characters.
     */
    public static function cup(string $key): string
    {
        return strtoupper('J'.substr(md5('cup'.$key), 0, 14));
    }
}
