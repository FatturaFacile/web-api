<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Queries;

use Modules\GrantsInnovation\Application\Services\DossierService;
use Modules\GrantsInnovation\Application\Services\ProjectService;
use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;
use Modules\GrantsInnovation\Domain\Enums\DossierStatus;
use Modules\GrantsInnovation\Domain\Enums\Light;
use Modules\GrantsInnovation\Models\F24CreditCeiling;
use Modules\GrantsInnovation\Models\InnovationProject;
use Modules\GrantsInnovation\Models\InvoiceComplianceCheck;
use Modules\GrantsInnovation\Models\RdInnosuisseTimesheet;
use Modules\GrantsInnovation\Models\Transition50Dossier;

/**
 * Cruscotto finanza agevolata: the KPI cards, the five-pillar traffic light of every dossier and the Swiss cash / in-kind balance.
 */
final class GrantsDashboardQuery
{
    public function __construct(private readonly DossierService $dossiers, private readonly ProjectService $projects) {}

    /**
     * @return array<string, mixed>
     */
    public function run(): array
    {
        $dossiers = Transition50Dossier::query()->with('project')->get();
        $quotas = F24CreditCeiling::query()->get();
        $openChecks = InvoiceComplianceCheck::query()->whereIn('compliance_status', [ComplianceStatus::MissingCup->value, ComplianceStatus::MissingClause->value, ComplianceStatus::MissingBoth->value])->count();
        $unverifiedSheets = RdInnosuisseTimesheet::query()->where('double_dipping_verified', false)->count();

        $assets = $dossiers->map(function (Transition50Dossier $dossier): array {
            $state = $dossier->status === DossierStatus::Closed && is_array($dossier->compliance_pillars_state) ? $dossier->compliance_pillars_state : $this->dossiers->pillars($dossier);

            return [
                'dossier_id' => (string) $dossier->id,
                'project_id' => (string) $dossier->project_id,
                'project_code' => $dossier->project->code,
                'project_title' => $dossier->project->title,
                'fixed_asset_id' => $dossier->fixed_asset_id === null ? null : (string) $dossier->fixed_asset_id,
                'investment_amount' => (float) $dossier->investment_amount,
                'tax_credit_amount' => (float) $dossier->calculated_tax_credit_amount,
                'status' => $dossier->status->value,
                'pillars' => $state['pillars'],
                'overall' => $state['overall'],
            ];
        })->values();

        $swiss = InnovationProject::query()->whereIn('project_type', ['Innosuisse_CH', 'SefriHorizon_CH'])->get()->map(function (InnovationProject $project): array {
            return ['project_id' => (string) $project->id, 'code' => $project->code, 'title' => $project->title] + $this->projects->contributionBalance($project);
        })->values();

        return [
            'kpis' => [
                'subsidized_investments' => round((float) $dossiers->sum('investment_amount'), 2),
                'accrued_tax_credits' => round((float) $dossiers->sum('calculated_tax_credit_amount'), 2),
                'available_f24_ceiling' => round((float) $quotas->where('unlock_condition_met', true)->sum('available_balance'), 2),
                'locked_f24_ceiling' => round((float) $quotas->where('unlock_condition_met', false)->sum('available_balance'), 2),
                'blocked_compliance_alerts' => $openChecks + $assets->where('overall', Light::Red->value)->count() + $unverifiedSheets,
                'open_invoice_anomalies' => $openChecks,
                'unverified_timesheets' => $unverifiedSheets,
                'ch_in_kind_booked' => round((float) $swiss->sum('in_kind_booked'), 2),
                'ch_in_kind_budget' => round((float) $swiss->sum('in_kind_budget'), 2),
                'ch_cash_paid' => round((float) $swiss->sum('cash_paid'), 2),
                'ch_cash_budget' => round((float) $swiss->sum('cash_budget'), 2),
            ],
            'assets' => $assets->all(),
            'swiss_projects' => $swiss->all(),
            'projects_total' => InnovationProject::query()->count(),
        ];
    }
}
