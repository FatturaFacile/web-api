<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the unified scadenzario and of the proforma / credit note / self-invoice list. Each entry is
 * [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 */
final class ScadenzarioDocumentsFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.SCADENZARIO' => ['Scadenzario unico', 'Unified scadenzario', 'Fälligkeitsübersicht', 'Échéancier unifié'],
            'NAV.SALES_DOCUMENTS' => ['Proforma, note di credito, autofatture', 'Proforma, credit notes, self-invoices', 'Proforma, Gutschriften, Eigenrechnungen', 'Proforma, notes de crédit, autofactures'],

            'SCADENZARIO.TITLE' => ['Scadenzario unico', 'Unified scadenzario', 'Fälligkeitsübersicht', 'Échéancier unifié'],
            'SCADENZARIO.SUBTITLE' => ['Incassi, pagamenti ai fornitori e F24 di un periodo su un solo calendario.', 'Collections, supplier payments and F24 of a period on one calendar.', 'Eingänge, Lieferantenzahlungen und F24 eines Zeitraums in einem Kalender.', 'Encaissements, paiements fournisseurs et F24 d’une période sur un seul calendrier.'],
            'SCADENZARIO.FROM' => ['Dal', 'From', 'Von', 'Du'],
            'SCADENZARIO.TO' => ['Al', 'To', 'Bis', 'Au'],
            'SCADENZARIO.SOURCES.receivables' => ['Crediti verso clienti', 'Customer receivables', 'Kundenforderungen', 'Créances clients'],
            'SCADENZARIO.SOURCES.payables' => ['Debiti verso fornitori', 'Supplier payables', 'Lieferantenverbindlichkeiten', 'Dettes fournisseurs'],
            'SCADENZARIO.SOURCES.f24' => ['F24', 'F24', 'F24', 'F24'],
            'SCADENZARIO.SOURCE.RECEIVABLE' => ['Incasso', 'Collection', 'Eingang', 'Encaissement'],
            'SCADENZARIO.SOURCE.PAYABLE' => ['Pagamento', 'Payment', 'Zahlung', 'Paiement'],
            'SCADENZARIO.SOURCE.F24_DELEGATION' => ['Delega F24', 'F24 delegation', 'F24-Vollmacht', 'Délégation F24'],
            'SCADENZARIO.SOURCE.F24_DEADLINE' => ['Scadenza F24', 'F24 deadline', 'F24-Frist', 'Échéance F24'],
            'SCADENZARIO.IN' => ['In entrata', 'Incoming', 'Eingehend', 'Entrant'],
            'SCADENZARIO.OUT' => ['In uscita', 'Outgoing', 'Ausgehend', 'Sortant'],
            'SCADENZARIO.NET' => ['Saldo', 'Net', 'Saldo', 'Solde'],
            'SCADENZARIO.TRUNCATED' => ['Troppe scadenze: sono mostrate le prime 500. Restringi il periodo.', 'Too many entries: the first 500 are shown. Narrow the period.', 'Zu viele Einträge: Es werden die ersten 500 angezeigt. Verkürzen Sie den Zeitraum.', 'Trop d’échéances : les 500 premières sont affichées. Réduisez la période.'],
            'SCADENZARIO.EMPTY' => ['Nessuna scadenza nel periodo.', 'Nothing falls due in this period.', 'Keine Fälligkeiten in diesem Zeitraum.', 'Aucune échéance sur cette période.'],
            'SCADENZARIO.LOAD_ERROR' => ['Impossibile caricare lo scadenzario.', 'Could not load the scadenzario.', 'Die Fälligkeitsübersicht konnte nicht geladen werden.', 'Impossible de charger l’échéancier.'],
            'SCADENZARIO.COL_DUE' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'SCADENZARIO.COL_SOURCE' => ['Tipo', 'Type', 'Typ', 'Type'],
            'SCADENZARIO.COL_DOCUMENT' => ['Documento', 'Document', 'Dokument', 'Document'],
            'SCADENZARIO.COL_COUNTERPARTY' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'SCADENZARIO.COL_AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'SCADENZARIO.COL_STATE' => ['Stato', 'State', 'Zustand', 'État'],
            'SCADENZARIO.OVERDUE' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],

            'SALES_DOCUMENTS.TITLE' => ['Proforma, note di credito e autofatture', 'Proforma, credit notes and self-invoices', 'Proforma, Gutschriften und Eigenrechnungen', 'Proforma, notes de crédit et autofactures'],
            'SALES_DOCUMENTS.SUBTITLE' => ['I documenti che non sono una fattura di vendita ordinaria, in un solo posto.', 'The documents that are not an ordinary sales invoice, in one place.', 'Die Dokumente, die keine gewöhnliche Verkaufsrechnung sind, an einem Ort.', 'Les documents qui ne sont pas une facture de vente ordinaire, au même endroit.'],
            'SALES_DOCUMENTS.KIND.proforma' => ['Proforma', 'Proforma', 'Proforma', 'Proforma'],
            'SALES_DOCUMENTS.KIND.credit_note' => ['Note di credito', 'Credit notes', 'Gutschriften', 'Notes de crédit'],
            'SALES_DOCUMENTS.KIND.self_invoice' => ['Autofatture', 'Self-invoices', 'Eigenrechnungen', 'Autofactures'],
            'SALES_DOCUMENTS.HINT.proforma' => ['Il proforma non è un documento fiscale e non apre un credito.', 'A proforma is not a tax document and opens no receivable.', 'Eine Proforma ist kein Steuerdokument und eröffnet keine Forderung.', 'Une proforma n’est pas un document fiscal et n’ouvre aucune créance.'],
            'SALES_DOCUMENTS.HINT.credit_note' => ['La nota di credito (TD04) riduce il credito del cliente.', 'A credit note (TD04) reduces what the customer owes.', 'Eine Gutschrift (TD04) verringert die Forderung gegen den Kunden.', 'Une note de crédit (TD04) réduit la créance sur le client.'],
            'SALES_DOCUMENTS.HINT.self_invoice' => ['Le autofatture (TD16-TD23, TD27-TD29) registrano l’IVA senza aprire un credito verso la controparte.', 'Self-invoices (TD16-TD23, TD27-TD29) record VAT without opening a receivable from the counterparty.', 'Eigenrechnungen (TD16-TD23, TD27-TD29) erfassen die MwSt, ohne eine Forderung gegen die Gegenpartei zu eröffnen.', 'Les autofactures (TD16-TD23, TD27-TD29) enregistrent la TVA sans ouvrir de créance sur la contrepartie.'],
            'SALES_DOCUMENTS.EMPTY' => ['Nessun documento di questo tipo.', 'No documents of this kind.', 'Keine Dokumente dieser Art.', 'Aucun document de ce type.'],
            'SALES_DOCUMENTS.LOAD_ERROR' => ['Impossibile caricare i documenti.', 'Could not load the documents.', 'Die Dokumente konnten nicht geladen werden.', 'Impossible de charger les documents.'],
            'SALES_DOCUMENTS.COL_NUMBER' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'SALES_DOCUMENTS.COL_SDI_TYPE' => ['Tipo SDI', 'SDI type', 'SDI-Typ', 'Type SDI'],
            'SALES_DOCUMENTS.COL_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'SALES_DOCUMENTS.COL_DUE' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'SALES_DOCUMENTS.COL_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'SALES_DOCUMENTS.COL_STATE' => ['Stato', 'State', 'Zustand', 'État'],
        ];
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

        return $resolved;
    }
}
