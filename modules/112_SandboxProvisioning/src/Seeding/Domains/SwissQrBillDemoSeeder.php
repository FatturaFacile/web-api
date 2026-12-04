<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\Identifiers;

/**
 * Swiss QR-bills of the domestic CHF invoices: invoice_qr_bill_data with the creditor and debtor blocks and a payment reference with a valid check digit.
 * Customers on the QR-IBAN get a 27 digit QRR reference (modulo 10 recursive), the others a creditor reference ISO 11649 (SCOR) on the normal IBAN, as the
 * QR-bill rules require. The reference is also stored on the invoice, where the camt.053 reconciliation finds it again.
 */
final class SwissQrBillDemoSeeder implements DemoDomainSeeder
{
    public const string QRR_PREFIX = '990012';

    public function code(): string
    {
        return 'swiss_qr_bills';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss();
    }

    public function seed(DemoSeedContext $context): int
    {
        $tenantId = $context->tenantId();
        $profile = (array) ($context->blueprint->company_profile ?? []);
        DB::table('tenants')->where('id', $tenantId)->update(['qrr_prefix' => self::QRR_PREFIX, 'default_reference_type' => 'QRR']);

        $creditor = [
            'name' => $profile['legal_name'] ?? $context->tenant->legal_name,
            'street' => 'Via Industria',
            'house_number' => '14',
            'zip' => '6900',
            'city' => $profile['city'] ?? 'Lugano',
            'country' => 'CH',
        ];

        $docs = (array) $context->get('sales.invoices', []);
        $rows = [];
        foreach ($docs as $i => $doc) {
            if ($doc['kind'] !== 'invoice' || $doc['is_export']) {
                continue;
            }
            $customer = $doc['customer'];
            $useQrr = $customer['index'] % 3 !== 0;
            $reference = $useQrr
                ? self::qrr($customer['index'] + 1, $doc['year'], $doc['seq'])
                : Identifiers::scorReference(sprintf('%02d%d%05d', $customer['index'] + 1, $doc['year'], $doc['seq']));

            $docs[$i]['qr_reference'] = $reference;
            DB::table('invoices')->where('id', $doc['id'])->update(['qr_reference' => $reference]);
            $rows[] = [
                'id' => $context->id('qr-bill-'.$doc['id']),
                'tenant_id' => $tenantId,
                'invoice_id' => $doc['id'],
                'qr_iban' => $useQrr ? (string) ($profile['qr_iban'] ?? $context->tenant->qr_iban) : (string) ($profile['iban'] ?? $context->tenant->iban),
                'scor_reference' => $reference,
                'creditor_info' => $creditor,
                'debtor_info' => [
                    'name' => $customer['name'],
                    'street' => preg_replace('/\s+\d+\w*$/', '', $customer['street']),
                    'house_number' => preg_match('/(\d+\w*)$/', $customer['street'], $m) ? $m[1] : null,
                    'zip' => $customer['zip'],
                    'city' => $customer['city'],
                    'country' => $customer['country'],
                ],
            ];
        }
        $context->put('sales.invoices', $docs);

        return DemoDb::insert($context, 'invoice_qr_bill_data', $rows);
    }

    public static function qrr(int $customerNumber, int $year, int $sequence): string
    {
        return Identifiers::qrrReference(self::QRR_PREFIX, sprintf('%04d%d%06d', $customerNumber, $year, $sequence));
    }
}
