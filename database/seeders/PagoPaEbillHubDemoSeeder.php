<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Illuminate\Support\Carbon;
use Modules\CorporateGroup\Models\Company;
use Modules\PagoPaEbillHub\Application\Commands\IngestPagoPaRtReceiptCommand;
use Modules\PagoPaEbillHub\Application\Commands\IngestPagoPaRtReceiptHandler;
use Modules\PagoPaEbillHub\Application\Commands\PublishPagoPaDebtPositionsBatchCommand;
use Modules\PagoPaEbillHub\Application\Commands\PublishPagoPaDebtPositionsBatchHandler;
use Modules\PagoPaEbillHub\Application\Commands\ReconcilePagoPaFdrFlowWithBankStatementCommand;
use Modules\PagoPaEbillHub\Application\Commands\ReconcilePagoPaFdrFlowWithBankStatementHandler;
use Modules\PagoPaEbillHub\Application\Services\DebtPositionService;
use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;
use Modules\PagoPaEbillHub\Domain\Enums\EbillNetwork;
use Modules\PagoPaEbillHub\Domain\Enums\FallbackChannel;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaProvider;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaTransport;
use Modules\PagoPaEbillHub\Domain\Enums\SubscriptionStatus;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\PagoPaEbillHub\Models\EbillRecipientSubscription;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use Modules\SwissEbill\Domain\Support\BillerIdValidator;

/**
 * PagoPA & eBill hub (Mod 351) for the first company of the installation, so the cockpit and the monitor are populated in demo environments:
 *  - an Italian creditor institution on the sandbox node with a published single-payment notice, a paid one (receipt) whose reporting flow is imported, and an
 *    installment plan with a TEFA split;
 *  - two Swiss billers (an SA and a Sagl of the group) with their eBill subscriptions (active, not subscribed, waiting for consent).
 * Idempotent: every row is keyed by its natural identifier. The fiscal codes, IBANs and biller ids are the published example values of the schemes, not real
 * parties; the interface texts are in the frontend dictionary seeders.
 */
final class PagoPaEbillHubDemoSeeder extends Seeder
{
    private const string CREDITOR_FISCAL_CODE = '00000000019';

    private const string EXAMPLE_IBAN = 'IT60X0542811101000000123456';

    private const string EXAMPLE_TEFA_IBAN = 'IT02L1234512345123456789012';

    public function run(): void
    {
        $tenant = Tenant::query()->orderBy('created_at')->first();

        if ($tenant === null) {
            return;
        }

        app(TenantContext::class)->runWithTenant($tenant, function (): void {
            $this->pagopa();
            $this->ebill();
        });
    }

    private function pagopa(): void
    {
        $company = Company::query()->orderBy('created_at')->first();

        $config = PagoPaIntermediaryConfig::query()->firstOrCreate(
            ['creditor_fiscal_code' => self::CREDITOR_FISCAL_CODE, 'station_id' => '00000000019_01'],
            [
                'company_id' => $company?->id,
                'creditor_name' => 'Comune di Esempio',
                'intermediary_id' => '00000000019',
                'application_code' => '02',
                'aux_digit' => AuxDigit::Aux3,
                'segregation_code' => '01',
                'cbill_code' => 'AAAAA',
                'transport' => PagoPaTransport::Rest,
                'provider' => PagoPaProvider::Sandbox,
                'default_iban' => self::EXAMPLE_IBAN,
                'secondary_iban' => self::EXAMPLE_TEFA_IBAN,
                'split_rules' => [['iban' => self::EXAMPLE_TEFA_IBAN, 'label' => 'TEFA', 'kind' => 'tefa', 'percentage' => 5]],
                'is_active' => true,
            ],
        );

        if (PagoPaDebtPosition::query()->where('config_id', $config->id)->exists()) {
            return;
        }

        $positions = app(DebtPositionService::class);
        $due = Carbon::today()->addDays(30)->toDateString();

        $single = $positions->create(['config_id' => $config->id, 'debtor_full_name' => 'Mario Rossi', 'debtor_fiscal_code' => 'RSSMRA80A01H501U', 'amount_cents' => 12500, 'due_date' => $due, 'causale' => 'Canone servizi 2028']);
        $paid = $positions->create(['config_id' => $config->id, 'debtor_full_name' => 'Giulia Bianchi', 'debtor_fiscal_code' => 'BNCGLI85C41F205Z', 'amount_cents' => 48000, 'due_date' => $due, 'causale' => 'Tariffa rifiuti 2028']);
        $plan = $positions->create([
            'config_id' => $config->id, 'debtor_full_name' => 'Officina Verdi S.r.l.', 'debtor_fiscal_code' => '01234567897', 'amount_cents' => 90000, 'due_date' => $due, 'causale' => 'Occupazione suolo pubblico 2028',
            'installments' => [
                ['amount_cents' => 30000, 'due_date' => Carbon::today()->addDays(30)->toDateString()],
                ['amount_cents' => 30000, 'due_date' => Carbon::today()->addDays(60)->toDateString()],
                ['amount_cents' => 30000, 'due_date' => Carbon::today()->addDays(90)->toDateString()],
            ],
            'splits' => [['iban' => self::EXAMPLE_TEFA_IBAN, 'label' => 'TEFA', 'kind' => 'tefa', 'percentage' => 5]],
        ]);

        app(PublishPagoPaDebtPositionsBatchHandler::class)->handle(new PublishPagoPaDebtPositionsBatchCommand($config->id, [(string) $single->id, (string) $paid->id, (string) $plan->id]));

        app(IngestPagoPaRtReceiptHandler::class)->handle(new IngestPagoPaRtReceiptCommand((string) json_encode([
            'iuv' => $paid->iuv, 'ccp' => 'DEMO-CCP-0001', 'psp_id' => 'DEMOPSP01', 'psp_name' => 'Banca Demo', 'payment_channel' => 'app',
            'paid_amount_cents' => 48000, 'fee_cents' => 100, 'payment_timestamp' => Carbon::now()->subDay()->toIso8601String(),
        ]), 'json', (string) $config->id));

        app(ReconcilePagoPaFdrFlowWithBankStatementHandler::class)->handle(new ReconcilePagoPaFdrFlowWithBankStatementCommand((string) json_encode([
            'flow_id' => Carbon::today()->format('Y-m-d').'DEMOPSP01-0001', 'flow_date' => Carbon::today()->toDateString(), 'psp_id' => 'DEMOPSP01', 'psp_name' => 'Banca Demo',
            'iur' => 'DEMO-IUR-0001', 'regulation_date' => Carbon::today()->toDateString(), 'total_payments_count' => 1, 'total_amount_cents' => 48000,
            'items' => [['iuv' => $paid->iuv, 'iur' => 'DEMO-IUR-0001', 'paid_amount_cents' => 48000, 'outcome_code' => '0', 'settlement_date' => Carbon::today()->toDateString()]],
        ]), 'json', (string) $config->id));
    }

    private function ebill(): void
    {
        $companies = Company::query()->orderBy('created_at')->limit(2)->get();
        $billers = [
            ['biller_id' => $this->billerId('4100000000000001'), 'biller_name' => 'Demo Treuhand AG', 'uid' => 'CHE-100.000.001', 'qr_iban' => 'CH4431999123000889012', 'iban' => 'CH9300762011623852957', 'fallback' => FallbackChannel::EmailQrBill],
            ['biller_id' => $this->billerId('4100000000000002'), 'biller_name' => 'Demo Servizi Sagl', 'uid' => 'CHE-100.000.002', 'qr_iban' => null, 'iban' => 'CH5604835012345678009', 'fallback' => FallbackChannel::Both],
        ];

        $profiles = [];

        foreach ($billers as $index => $biller) {
            $profiles[] = EbillBillerProfile::query()->firstOrCreate(
                ['biller_id' => $biller['biller_id']],
                [
                    'company_id' => $companies->get($index)?->id,
                    'biller_name' => $biller['biller_name'],
                    'uid_che' => $biller['uid'],
                    'network_partner' => EbillNetwork::SixPaynet,
                    'provider' => 'sandbox_simulator',
                    'default_iban' => $biller['iban'],
                    'default_qr_iban' => $biller['qr_iban'],
                    'standing_approval_enabled' => $index === 0,
                    'fallback_channel' => $biller['fallback'],
                    'fallback_delay_hours' => $index === 0 ? 0 : 72,
                    'attach_courtesy_pdf' => true,
                    'active' => true,
                ],
            );
        }

        $statuses = [SubscriptionStatus::Active, SubscriptionStatus::NotSubscribed, SubscriptionStatus::PendingConsent];
        $customers = Contact::query()->where('type', 'customer')->where('country', 'CH')->orderBy('created_at')->limit(3)->get();

        foreach ($customers as $index => $customer) {
            EbillRecipientSubscription::query()->firstOrCreate(
                ['biller_profile_id' => $profiles[0]->id, 'customer_id' => $customer->id],
                [
                    'ebill_account_id' => $statuses[$index] === SubscriptionStatus::Active ? '41'.str_pad((string) ($index + 1), 15, '0', STR_PAD_LEFT) : null,
                    'lookup_email' => $customer->email,
                    'lookup_uid' => $customer->uid_number,
                    'subscription_status' => $statuses[$index],
                    'standing_approval_active' => $statuses[$index] === SubscriptionStatus::Active,
                    'last_verified_at' => now(),
                ],
            );
        }
    }

    private function billerId(string $sixteenDigits): string
    {
        return $sixteenDigits.BillerIdValidator::checkDigit($sixteenDigits);
    }
}
