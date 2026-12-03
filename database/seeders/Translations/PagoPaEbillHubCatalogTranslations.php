<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalog of the PagoPA & eBill hub (Mod 351): the labels of the enumerations (PAGOPA.V.*, EBILL_HUB.V.*) and the texts of the API codes (PAGOPA.MSG.*,
 * PAGOPA.ERR.*, EBILL_HUB.MSG.*, EBILL_HUB.ERR.*). The API codes are not written twice: they are the messages and errors of lang/{locale}/pagopa_ebill_hub.php
 * (the texts of the API responses), with the `:name` placeholders turned into the `{name}` placeholders of the client. The screens of the hub are in
 * PagoPaEbillHubUiFrontendTranslations and must not repeat these families.
 * Each enumeration entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 */
final class PagoPaEbillHubCatalogTranslations
{
    /** Error and message codes that belong to the eBill hub (the others belong to the pagoPA hub). */
    private const array EBILL_CODES = [
        'biller_id_invalid', 'uid_invalid', 'biller_exists', 'biller_not_found', 'lookup_identifier_missing', 'biller_profile_required', 'biller_inactive',
        'already_transmitted', 'fallback_already_executed', 'fallback_recipient_missing', 'transmission_not_in_hub', 'fallback_not_allowed', 'transmission_not_found',
        'redispatch_not_allowed', 'biller_saved', 'biller_deleted', 'recipient_verified', 'ebill_dispatched', 'fallback_executed', 'synced',
    ];

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::pagopaLabels(),
            self::ebillLabels(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved + self::codes($locale);
    }

    /**
     * @return array<string, string>
     */
    private static function codes(string $locale): array
    {
        $lang = require dirname(__DIR__, 3)."/lang/{$locale}/pagopa_ebill_hub.php";
        $resolved = [];

        foreach (['messages' => 'MSG', 'errors' => 'ERR'] as $group => $family) {
            foreach ((array) ($lang[$group] ?? []) as $code => $text) {
                $scope = in_array($code, self::EBILL_CODES, true) ? 'EBILL_HUB' : 'PAGOPA';
                $resolved["{$scope}.{$family}.{$code}"] = (string) preg_replace('/:([a-z_]+)/', '{$1}', (string) $text);
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pagopaLabels(): array
    {
        return [
            'PAGOPA.V.AUX_DIGIT.0' => ['0 - Codice applicazione + progressivo', '0 - Application code + progressive', '0 - Applikationscode + Laufnummer', '0 - Code application + progressif'],
            'PAGOPA.V.AUX_DIGIT.1' => ['1 - Progressivo a 17 cifre', '1 - 17-digit progressive', '1 - 17-stellige Laufnummer', '1 - Progressif à 17 chiffres'],
            'PAGOPA.V.AUX_DIGIT.2' => ['2 - Progressivo a 15 cifre + controllo', '2 - 15-digit progressive + check digits', '2 - 15-stellige Laufnummer + Prüfziffern', '2 - Progressif à 15 chiffres + contrôle'],
            'PAGOPA.V.AUX_DIGIT.3' => ['3 - Codice di segregazione + progressivo', '3 - Segregation code + progressive', '3 - Segregationscode + Laufnummer', '3 - Code de ségrégation + progressif'],

            'PAGOPA.V.GPD_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'PAGOPA.V.GPD_STATUS.pending_publish' => ['In pubblicazione', 'Publishing', 'Wird veröffentlicht', 'En publication'],
            'PAGOPA.V.GPD_STATUS.published' => ['Pubblicata', 'Published', 'Veröffentlicht', 'Publiée'],
            'PAGOPA.V.GPD_STATUS.updated' => ['Aggiornata', 'Updated', 'Aktualisiert', 'Mise à jour'],
            'PAGOPA.V.GPD_STATUS.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'PAGOPA.V.GPD_STATUS.expired' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],

            'PAGOPA.V.PAYMENT_STATUS.unpaid' => ['Non pagata', 'Unpaid', 'Unbezahlt', 'Impayée'],
            'PAGOPA.V.PAYMENT_STATUS.partially_paid' => ['Pagata in parte', 'Partially paid', 'Teilweise bezahlt', 'Partiellement payée'],
            'PAGOPA.V.PAYMENT_STATUS.paid_rt' => ['Pagata (RT)', 'Paid (RT)', 'Bezahlt (RT)', 'Payée (RT)'],
            'PAGOPA.V.PAYMENT_STATUS.reconciled_fdr' => ['Riconciliata (FDR)', 'Reconciled (FDR)', 'Abgestimmt (FDR)', 'Rapprochée (FDR)'],
            'PAGOPA.V.PAYMENT_STATUS.refunded' => ['Rimborsata', 'Refunded', 'Erstattet', 'Remboursée'],

            'PAGOPA.V.FDR_STATUS.imported' => ['Importato', 'Imported', 'Importiert', 'Importé'],
            'PAGOPA.V.FDR_STATUS.matched_iur' => ['IUR abbinato', 'IUR matched', 'IUR zugeordnet', 'IUR rapproché'],
            'PAGOPA.V.FDR_STATUS.reconciled_ledger' => ['Riconciliato in contabilità', 'Reconciled in the ledger', 'Im Hauptbuch abgestimmt', 'Rapproché en comptabilité'],
            'PAGOPA.V.FDR_STATUS.discrepancy' => ['Discrepanza', 'Discrepancy', 'Abweichung', 'Écart'],

            'PAGOPA.V.INSTALLMENT_STATUS.unpaid' => ['Non pagata', 'Unpaid', 'Unbezahlt', 'Impayée'],
            'PAGOPA.V.INSTALLMENT_STATUS.paid' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
            'PAGOPA.V.INSTALLMENT_STATUS.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'PAGOPA.V.INSTALLMENT_STATUS.expired' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],

            'PAGOPA.V.TRANSPORT.rest' => ['REST', 'REST', 'REST', 'REST'],
            'PAGOPA.V.TRANSPORT.soap' => ['SOAP', 'SOAP', 'SOAP', 'SOAP'],

            'PAGOPA.V.SPLIT_KIND.primary' => ['Beneficiario principale', 'Primary beneficiary', 'Hauptbegünstigter', 'Bénéficiaire principal'],
            'PAGOPA.V.SPLIT_KIND.secondary' => ['Beneficiario secondario', 'Secondary beneficiary', 'Sekundärer Begünstigter', 'Bénéficiaire secondaire'],
            'PAGOPA.V.SPLIT_KIND.tefa' => ['TEFA / ente partner', 'TEFA / partner entity', 'TEFA / Partnerstelle', 'TEFA / entité partenaire'],

            'PAGOPA.V.RECON_STATE.reconciled' => ['Riconciliata', 'Reconciled', 'Abgestimmt', 'Rapprochée'],
            'PAGOPA.V.RECON_STATE.partial' => ['In attesa di riconciliazione', 'Waiting for reconciliation', 'Abstimmung ausstehend', 'En attente de rapprochement'],
            'PAGOPA.V.RECON_STATE.discrepancy' => ['Discrepanza', 'Discrepancy', 'Abweichung', 'Écart'],
            'PAGOPA.V.RECON_STATE.open' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ebillLabels(): array
    {
        return [
            'EBILL_HUB.V.SUB_STATUS.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'EBILL_HUB.V.SUB_STATUS.not_subscribed' => ['Non iscritto', 'Not subscribed', 'Nicht angemeldet', 'Non inscrit'],
            'EBILL_HUB.V.SUB_STATUS.blocked' => ['Bloccato', 'Blocked', 'Gesperrt', 'Bloqué'],
            'EBILL_HUB.V.SUB_STATUS.pending_consent' => ['In attesa di consenso', 'Waiting for consent', 'Zustimmung ausstehend', 'En attente de consentement'],

            'EBILL_HUB.V.TX_STATUS.queued' => ['In coda', 'Queued', 'In Warteschlange', 'En file d\'attente'],
            'EBILL_HUB.V.TX_STATUS.submitted' => ['Inviato alla rete', 'Submitted', 'An das Netz übermittelt', 'Transmis au réseau'],
            'EBILL_HUB.V.TX_STATUS.delivered_to_ebanking' => ['Consegnato all\'e-banking', 'Delivered to e-banking', 'Im E-Banking zugestellt', 'Remis à l\'e-banking'],
            'EBILL_HUB.V.TX_STATUS.viewed' => ['Visualizzato', 'Viewed', 'Angesehen', 'Consulté'],
            'EBILL_HUB.V.TX_STATUS.approved_for_payment' => ['Approvato per il pagamento', 'Approved for payment', 'Zur Zahlung freigegeben', 'Approuvé pour paiement'],
            'EBILL_HUB.V.TX_STATUS.paid' => ['Pagato', 'Paid', 'Bezahlt', 'Payé'],
            'EBILL_HUB.V.TX_STATUS.rejected' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
            'EBILL_HUB.V.TX_STATUS.fallback_triggered' => ['Fallback QR-bill eseguito', 'QR-bill fallback triggered', 'QR-Rechnung-Fallback ausgelöst', 'Repli QR-facture déclenché'],

            'EBILL_HUB.V.FALLBACK.email_qr_bill' => ['E-mail con QR-bill', 'E-mail with QR-bill', 'E-Mail mit QR-Rechnung', 'E-mail avec QR-facture'],
            'EBILL_HUB.V.FALLBACK.postal_mod190' => ['Spedizione postale (coda di stampa)', 'Postal dispatch (print queue)', 'Postversand (Druckwarteschlange)', 'Envoi postal (file d\'impression)'],
            'EBILL_HUB.V.FALLBACK.both' => ['E-mail e spedizione postale', 'E-mail and postal dispatch', 'E-Mail und Postversand', 'E-mail et envoi postal'],

            'EBILL_HUB.V.NETWORK.six_paynet' => ['SIX Paynet', 'SIX Paynet', 'SIX Paynet', 'SIX Paynet'],
            'EBILL_HUB.V.NETWORK.postfinance' => ['PostFinance', 'PostFinance', 'PostFinance', 'PostFinance'],

            'EBILL_HUB.V.PROVIDER.sandbox' => ['Simulatore sandbox', 'Sandbox simulator', 'Sandbox-Simulator', 'Simulateur sandbox'],
            'EBILL_HUB.V.PROVIDER.sandbox_simulator' => ['Simulatore sandbox', 'Sandbox simulator', 'Sandbox-Simulator', 'Simulateur sandbox'],
            'EBILL_HUB.V.PROVIDER.six_paynet_direct' => ['SIX Paynet (diretto)', 'SIX Paynet (direct)', 'SIX Paynet (direkt)', 'SIX Paynet (direct)'],
            'EBILL_HUB.V.PROVIDER.postfinance_ebill' => ['PostFinance eBill', 'PostFinance eBill', 'PostFinance eBill', 'PostFinance eBill'],
        ];
    }
}
