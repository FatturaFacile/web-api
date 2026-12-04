<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Queries;

use Illuminate\Support\Facades\DB;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\BillsPortfolio\Application\Services\CastellettoService;
use Modules\BillsPortfolio\Application\Services\ProtestService;
use Modules\BillsPortfolio\Application\Services\StampRuleService;
use Modules\BillsPortfolio\Domain\Enums\CastellettoLight;
use Modules\BillsPortfolio\Domain\Enums\DossierKind;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Enums\ListStatus;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;
use Modules\BillsPortfolio\Domain\Enums\RecoveryStatus;
use Modules\BillsPortfolio\Domain\Enums\StampStatus;
use Modules\BillsPortfolio\Domain\Services\EffectStateMachine;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Models\PortfolioEffect;
use Modules\CollectionRemittances\Application\Services\InstallmentPortfolio;

/**
 * Read models of the portfolio: the dashboard of the vault, the receivables and supplier items an effect can be tied to, and the dictionary of the
 * codes the screens translate.
 */
final class PortfolioQueries
{
    public function __construct(
        private readonly InstallmentPortfolio $installments,
        private readonly CastellettoService $castelletto,
        private readonly ProtestService $protests,
        private readonly StampRuleService $stamps,
    ) {}

    /**
     * KPI cards: in the vault, endorsed, with the bank (discount / SBF / after collection / deposited cheques), maturing in 30 days, unpaid or protested,
     * the payable bills, the stamp duty to regularise and the castelletto available.
     *
     * @return array<string, mixed>
     */
    public function dashboard(): array
    {
        $rows = PortfolioEffect::query()->selectRaw('status, direction, COUNT(*) as effects, SUM(amount) as total')->groupBy('status', 'direction')->get();
        $card = static function (array $statuses, EffectDirection $direction) use ($rows): array {
            $matching = $rows->filter(static fn ($row): bool => $row->direction === $direction && in_array($row->status->value, array_map(static fn (EffectStatus $status): string => $status->value, $statuses), true));

            return ['count' => (int) $matching->sum('effects'), 'amount' => Money::norm($matching->sum('total'))];
        };

        $today = now()->toDateString();
        $limit = now()->addDays(30)->toDateString();
        $activeStatuses = array_map(static fn (EffectStatus $status): string => $status->value, [
            EffectStatus::IN_PORTAFOGLIO, EffectStatus::GIRATO_A_FORNITORE, EffectStatus::PRESENTATO_ALLO_SCONTO, EffectStatus::PRESENTATO_AL_SBF,
            EffectStatus::PRESENTATO_AL_DOPO_INCASSO, EffectStatus::VERSATO_IN_BANCA,
        ]);
        $maturing = PortfolioEffect::query()->where('direction', EffectDirection::ATTIVO->value)->whereIn('status', $activeStatuses)->whereDate('due_date', '>=', $today)->whereDate('due_date', '<=', $limit);
        $payableMaturing = PortfolioEffect::query()->where('direction', EffectDirection::PASSIVO->value)->where('status', EffectStatus::IN_PORTAFOGLIO->value)->whereDate('due_date', '>=', $today)->whereDate('due_date', '<=', $limit);
        $banks = $this->castelletto->dashboard();
        $ceiling = Money::sum(array_column($banks, 'ceiling_amount'));
        $used = Money::sum(array_column($banks, 'used_amount'));
        $available = Money::sub($ceiling, $used);
        $percentage = Money::isPositive($ceiling) ? round((float) bcdiv(bcmul($used, '100', 6), $ceiling, 6), 1) : 0.0;

        return [
            'in_vault' => $card([EffectStatus::IN_PORTAFOGLIO], EffectDirection::ATTIVO),
            'endorsed' => $card([EffectStatus::GIRATO_A_FORNITORE], EffectDirection::ATTIVO),
            'presented_discount_sbf' => $card([EffectStatus::PRESENTATO_ALLO_SCONTO, EffectStatus::PRESENTATO_AL_SBF, EffectStatus::PRESENTATO_AL_DOPO_INCASSO], EffectDirection::ATTIVO),
            'deposited_checks' => $card([EffectStatus::VERSATO_IN_BANCA], EffectDirection::ATTIVO),
            'maturing_30_days' => ['count' => (clone $maturing)->count(), 'amount' => Money::norm((clone $maturing)->sum('amount'))],
            'dishonored_protested' => $card([EffectStatus::INSOLUTO, EffectStatus::PROTESTATO], EffectDirection::ATTIVO),
            'payable_bills' => $card([EffectStatus::IN_PORTAFOGLIO, EffectStatus::PROTESTATO], EffectDirection::PASSIVO),
            'payable_maturing_30_days' => ['count' => (clone $payableMaturing)->count(), 'amount' => Money::norm((clone $payableMaturing)->sum('amount'))],
            'stamp_irregular' => ['count' => PortfolioEffect::query()->where('stamp_duty_status', StampStatus::INSUFFICIENTE->value)->whereNotIn('status', [EffectStatus::INCASSATO->value, EffectStatus::PAGATO->value, EffectStatus::RINNOVATO->value, EffectStatus::RICHIAMATO->value])->count()],
            'castelletto' => [
                'ceiling_amount' => $ceiling,
                'used_amount' => $used,
                'available_amount' => Money::isPositive($available) ? $available : '0.00',
                'utilization_percentage' => $percentage,
                'traffic_light' => CastellettoLight::forPercentage($percentage)->value,
                'banks' => $banks,
            ],
            'cases' => $this->protests->summary(),
        ];
    }

    /**
     * Open installments of the customer invoices an effect can cover.
     *
     * @param  array<string, mixed>  $filters  customer_id, due_from, due_to, currency
     * @return list<array<string, mixed>>
     */
    public function eligibleReceivables(array $filters): array
    {
        return $this->installments->open($filters)->map(static fn (array $row): array => [
            'installment_id' => (string) $row['installment']->id,
            'invoice_id' => (string) $row['invoice']->id,
            'invoice_number' => (string) $row['invoice']->invoice_number,
            'customer_id' => (string) $row['invoice']->contact_id,
            'sequence' => (int) $row['installment']->sequence,
            'due_date' => $row['installment']->due_date->toDateString(),
            'amount' => (string) $row['installment']->amount,
            'open_amount' => $row['open_amount'],
            'currency' => (string) ($row['invoice']->currency ?? 'EUR'),
        ])->values()->all();
    }

    /**
     * Open invoices of a supplier that a payable bill or an endorsement can settle.
     *
     * @return list<array<string, mixed>>
     */
    public function supplierOpenItems(string $supplierId): array
    {
        return ApOpenItem::query()
            ->where('supplier_id', $supplierId)
            ->where('kind', 'invoice')
            ->where('status', 'open')
            ->where('open_amount', '>', 0)
            ->orderBy('due_date')
            ->get()
            ->map(static fn (ApOpenItem $item): array => [
                'ap_open_item_id' => (string) $item->id,
                'supplier_id' => (string) $item->supplier_id,
                'document_number' => (string) $item->document_number,
                'due_date' => $item->due_date->toDateString(),
                'open_amount' => (string) $item->open_amount,
                'currency' => (string) $item->currency,
            ])->all();
    }

    /**
     * The codes of the module and the transitions of the state machine (the screens build the contextual menus from them).
     *
     * @return array<string, mixed>
     */
    public function dictionary(): array
    {
        $transitions = [];

        foreach ([EffectDirection::ATTIVO, EffectDirection::PASSIVO] as $direction) {
            foreach (EffectStatus::cases() as $status) {
                $transitions[$direction->value][$status->value] = array_map(static fn (EffectStatus $next): string => $next->value, EffectStateMachine::allowed($status, $direction));
            }
        }

        $types = [];

        foreach (EffectType::cases() as $type) {
            $types[] = ['value' => $type->value, 'direction' => $type->direction()->value, 'is_check' => $type->isCheck(), 'bears_stamp_duty' => $type->bearsStampDuty()];
        }

        $listTypes = [];

        foreach (PortfolioListType::cases() as $type) {
            $listTypes[] = ['value' => $type->value, 'effect_status' => $type->effectStatus()->value, 'uses_castelletto' => $type->usesCastelletto(), 'accepts' => array_values(array_map(static fn (EffectType $effect): string => $effect->value, array_filter(EffectType::cases(), static fn (EffectType $effect): bool => $type->accepts($effect))))];
        }

        return [
            'effect_types' => $types,
            'directions' => EffectDirection::values(),
            'statuses' => EffectStatus::values(),
            'transitions' => $transitions,
            'list_types' => $listTypes,
            'list_statuses' => ListStatus::values(),
            'dossier_kinds' => DossierKind::values(),
            'recovery_statuses' => RecoveryStatus::values(),
            'stamp_statuses' => StampStatus::values(),
            'traffic_lights' => CastellettoLight::values(),
            'stamp_country' => $this->stamps->country(),
            'countries' => DB::table('portfolio_stamp_rules')->whereNull('deleted_at')->distinct()->orderBy('country')->pluck('country')->all(),
        ];
    }
}
