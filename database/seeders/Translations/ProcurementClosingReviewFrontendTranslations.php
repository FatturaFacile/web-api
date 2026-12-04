<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the month-end GR/IR closing (invoiceMatching.grirClosing.*, Mod 048) and of the review of supplier order
 * confirmations beyond the tolerance (procurement.confirmationReview.*, Mod 046), plus the texts of the "confirmation
 * rejected" notification. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and
 * the French text fr-CH. Placeholders are written {name}.
 */
final class ProcurementClosingReviewFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.PROCUREMENT_INVOICE_MATCHING_GRIR' => ['Chiusura fatture da ricevere', 'GR/IR month-end closing', 'GR/IR-Monatsabschluss', 'Clôture mensuelle GR/IR'],
            'PAGE_TITLE.PROCUREMENT_INVOICE_MATCHING_GRIR' => ['Chiusura mensile fatture da ricevere (GR/IR)', 'GR/IR month-end closing (goods received not invoiced)', 'GR/IR-Monatsabschluss (gelieferte, nicht fakturierte Ware)', 'Clôture mensuelle GR/IR (marchandises reçues non facturées)'],
            'invoiceMatching.grirClosing.subtitle' => ['Ratei sulle merci ricevute e non ancora fatturate, con storno automatico il primo giorno del periodo successivo', 'Accrual of goods received and not yet invoiced, reversed automatically on the first day of the next period', 'Abgrenzung der gelieferten, noch nicht fakturierten Ware, automatisch storniert am ersten Tag der Folgeperiode', 'Régularisation des marchandises reçues et pas encore facturées, extournée automatiquement le premier jour de la période suivante'],
            'invoiceMatching.grirClosing.period' => ['Mese di chiusura', 'Closing month', 'Abschlussmonat', 'Mois de clôture'],
            'invoiceMatching.grirClosing.previewButton' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'invoiceMatching.grirClosing.closeButton' => ['Chiudi il mese e registra il rateo', 'Close the month and post the accrual', 'Monat abschliessen und Abgrenzung buchen', 'Clôturer le mois et comptabiliser la régularisation'],
            'invoiceMatching.grirClosing.confirmClose' => ['Registrare il rateo del mese? Lo storno verrà registrato il primo giorno del periodo successivo.', 'Post the accrual of the month? The reversal is posted on the first day of the next period.', 'Die Abgrenzung des Monats buchen? Die Stornierung erfolgt am ersten Tag der Folgeperiode.', 'Comptabiliser la régularisation du mois ? L\'extourne sera passée le premier jour de la période suivante.'],
            'invoiceMatching.grirClosing.totalAccrual' => ['Rateo totale', 'Total accrual', 'Abgrenzung total', 'Régularisation totale'],
            'invoiceMatching.grirClosing.lineCount' => ['Righe d\'ordine aperte', 'Open order lines', 'Offene Bestellpositionen', 'Lignes de commande ouvertes'],
            'invoiceMatching.grirClosing.reversalDate' => ['Data dello storno', 'Reversal date', 'Stornodatum', 'Date d\'extourne'],
            'invoiceMatching.grirClosing.standard' => ['Principio contabile', 'Accounting standard', 'Rechnungslegungsstandard', 'Norme comptable'],
            'invoiceMatching.grirClosing.clearingAccount' => ['Conto di transito GR/IR (dare)', 'GR/IR clearing account (debit)', 'GR/IR-Verrechnungskonto (Soll)', 'Compte de passage GR/IR (débit)'],
            'invoiceMatching.grirClosing.accruedAccount' => ['Conto fatture da ricevere (avere)', 'Accrued liability account (credit)', 'Konto passive Rechnungsabgrenzung (Haben)', 'Compte de passifs transitoires (crédit)'],
            'invoiceMatching.grirClosing.alreadyClosed' => ['Questo mese è già stato chiuso: la chiusura esistente non viene modificata.', 'This month is already closed: the existing closing is not changed.', 'Dieser Monat ist bereits abgeschlossen: der bestehende Abschluss wird nicht verändert.', 'Ce mois est déjà clôturé : la clôture existante n\'est pas modifiée.'],
            'invoiceMatching.grirClosing.noLines' => ['Nessuna merce ricevuta e non fatturata a fine mese', 'No goods received and not invoiced at month end', 'Keine gelieferte, nicht fakturierte Ware am Monatsende', 'Aucune marchandise reçue non facturée en fin de mois'],
            'invoiceMatching.grirClosing.noRuns' => ['Nessuna chiusura registrata', 'No closing recorded yet', 'Noch kein Abschluss erfasst', 'Aucune clôture enregistrée'],
            'invoiceMatching.grirClosing.history' => ['Chiusure registrate', 'Recorded closings', 'Erfasste Abschlüsse', 'Clôtures enregistrées'],
            'invoiceMatching.grirClosing.reverseButton' => ['Storna ora', 'Reverse now', 'Jetzt stornieren', 'Extourner maintenant'],
            'invoiceMatching.grirClosing.confirmReverse' => ['Registrare ora lo storno del rateo?', 'Post the reversal of the accrual now?', 'Die Stornierung der Abgrenzung jetzt buchen?', 'Comptabiliser maintenant l\'extourne de la régularisation ?'],
            'invoiceMatching.grirClosing.column.order' => ['Ordine', 'Order', 'Bestellung', 'Commande'],
            'invoiceMatching.grirClosing.column.received' => ['Ricevuto', 'Received', 'Geliefert', 'Reçu'],
            'invoiceMatching.grirClosing.column.returned' => ['Reso', 'Returned', 'Retourniert', 'Retourné'],
            'invoiceMatching.grirClosing.column.invoiced' => ['Fatturato', 'Invoiced', 'Fakturiert', 'Facturé'],
            'invoiceMatching.grirClosing.column.open' => ['Da fatturare', 'Not invoiced', 'Nicht fakturiert', 'Non facturé'],
            'invoiceMatching.grirClosing.column.overInvoiced' => ['Fatturato in eccesso', 'Over-invoiced', 'Überfakturiert', 'Surfacturé'],
            'invoiceMatching.grirClosing.column.unitPrice' => ['Prezzo d\'ordine', 'Order price', 'Bestellpreis', 'Prix de commande'],
            'invoiceMatching.grirClosing.column.amount' => ['Importo (valuta ordine)', 'Amount (order currency)', 'Betrag (Bestellwährung)', 'Montant (devise de la commande)'],
            'invoiceMatching.grirClosing.column.amountBase' => ['Importo (valuta contabile)', 'Amount (accounting currency)', 'Betrag (Buchungswährung)', 'Montant (devise comptable)'],
            'invoiceMatching.grirClosing.column.period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'invoiceMatching.grirClosing.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'invoiceMatching.grirClosing.column.reversal' => ['Storno', 'Reversal', 'Stornierung', 'Extourne'],
            'invoiceMatching.grirClosing.column.total' => ['Totale', 'Total', 'Total', 'Total'],
            'invoiceMatching.grirClosing.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'invoiceMatching.grirClosing.status.posted' => ['Registrata', 'Posted', 'Gebucht', 'Comptabilisée'],
            'invoiceMatching.grirClosing.status.reversed' => ['Stornata', 'Reversed', 'Storniert', 'Extournée'],
            'invoiceMatching.grirClosing.status.no_accrual' => ['Nessun rateo', 'No accrual', 'Keine Abgrenzung', 'Aucune régularisation'],
            'invoiceMatching.grirClosing.reversal.pending' => ['Storno in attesa', 'Reversal pending', 'Stornierung ausstehend', 'Extourne en attente'],
            'invoiceMatching.grirClosing.reversal.posted' => ['Stornato', 'Reversed', 'Storniert', 'Extourné'],
            'invoiceMatching.grirClosing.reversal.not_required' => ['Non necessario', 'Not required', 'Nicht erforderlich', 'Non requis'],
            'invoiceMatching.grirClosing.standardName.swiss_or' => ['CO / Swiss GAAP FER (Svizzera)', 'Swiss OR / Swiss GAAP FER', 'OR / Swiss GAAP FER (Schweiz)', 'CO / Swiss GAAP RPC (Suisse)'],
            'invoiceMatching.grirClosing.standardName.oic' => ['OIC (Italia)', 'Italian OIC', 'OIC (Italien)', 'OIC (Italie)'],
            'invoiceMatching.grirClosing.message.closed' => ['Chiusura GR/IR registrata', 'GR/IR closing posted', 'GR/IR-Abschluss gebucht', 'Clôture GR/IR comptabilisée'],
            'invoiceMatching.grirClosing.message.reversed' => ['Rateo stornato', 'Accrual reversed', 'Abgrenzung storniert', 'Régularisation extournée'],
            'invoiceMatching.grirClosing.message.genericError' => ['Operazione non riuscita', 'The operation failed', 'Der Vorgang ist fehlgeschlagen', 'L\'opération a échoué'],
            'invoiceMatching.grirClosing.message.loadError' => ['Impossibile caricare le chiusure GR/IR', 'The GR/IR closings could not be loaded', 'Die GR/IR-Abschlüsse konnten nicht geladen werden', 'Les clôtures GR/IR n\'ont pas pu être chargées'],

            'procurement.confirmationReview.status.pending' => ['Da rivedere', 'Waiting for review', 'Prüfung ausstehend', 'En attente de révision'],
            'procurement.confirmationReview.status.approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'procurement.confirmationReview.status.rejected' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'procurement.confirmationReview.pendingHint' => ['Lo scostamento supera la tolleranza: data promessa e prezzo non sono applicati all\'ordine finché la conferma non è approvata.', 'The variance exceeds the tolerance: the promised date and price are not applied to the order until the confirmation is approved.', 'Die Abweichung übersteigt die Toleranz: Zusagedatum und Preis werden erst nach der Genehmigung auf die Bestellung übertragen.', 'L\'écart dépasse la tolérance : la date promise et le prix ne sont appliqués à la commande qu\'après approbation de la confirmation.'],
            'procurement.confirmationReview.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'procurement.confirmationReview.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Rejeter'],
            'procurement.confirmationReview.applyPrice' => ['Applica i prezzi confermati alle righe dell\'ordine', 'Apply the confirmed prices to the order lines', 'Bestätigte Preise auf die Bestellpositionen übertragen', 'Appliquer les prix confirmés aux lignes de la commande'],
            'procurement.confirmationReview.notes' => ['Note (facoltative)', 'Notes (optional)', 'Notizen (optional)', 'Notes (facultatif)'],
            'procurement.confirmationReview.rejectReason' => ['Motivo del rifiuto (obbligatorio)', 'Reason for the rejection (required)', 'Ablehnungsgrund (erforderlich)', 'Motif du rejet (obligatoire)'],
            'procurement.confirmationReview.confirmApprove' => ['Conferma approvazione', 'Confirm approval', 'Genehmigung bestätigen', 'Confirmer l\'approbation'],
            'procurement.confirmationReview.confirmReject' => ['Conferma rifiuto', 'Confirm rejection', 'Ablehnung bestätigen', 'Confirmer le rejet'],
            'procurement.confirmationReview.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'procurement.confirmationReview.approved' => ['Conferma approvata e applicata all\'ordine', 'Confirmation approved and applied to the order', 'Bestätigung genehmigt und auf die Bestellung übertragen', 'Confirmation approuvée et appliquée à la commande'],
            'procurement.confirmationReview.rejected' => ['Conferma rifiutata: l\'acquirente è stato avvisato', 'Confirmation rejected: the buyer was notified', 'Bestätigung abgelehnt: der Einkäufer wurde benachrichtigt', 'Confirmation rejetée : l\'acheteur a été informé'],
            'procurement.confirmationReview.rejectionReason' => ['Motivo del rifiuto', 'Rejection reason', 'Ablehnungsgrund', 'Motif du rejet'],
            'procurement.confirmationReview.notification.rejectedTitle' => ['Conferma d\'ordine fornitore rifiutata', 'Supplier order confirmation rejected', 'Auftragsbestätigung des Lieferanten abgelehnt', 'Confirmation de commande fournisseur rejetée'],
            'procurement.confirmationReview.notification.rejectedBody' => ['La conferma {number} dell\'ordine {po} è stata rifiutata: {reason}', 'Confirmation {number} of order {po} was rejected: {reason}', 'Die Bestätigung {number} der Bestellung {po} wurde abgelehnt: {reason}', 'La confirmation {number} de la commande {po} a été rejetée : {reason}'],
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
            default => 1,
        };

        return array_map(static fn (array $texts): string => $texts[$index], self::definitions());
    }
}
