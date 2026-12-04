<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the purchasing consortium and of the "buy" execution tabs of the inventory optimization workspace (Mod 235): consent of the member
 * companies, supplier price breaks, consolidated demand runs, cost allocation statements and the purchase requisition drafts created from the
 * suggested purchase quantities. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text
 * fr-CH. Placeholders are written {name}. Zero key overlap with MultiEchelonInventoryUiFrontendTranslations (all keys live under MEIO.UI.cons.* and
 * MEIO.V.cons_*).
 */
final class PurchasingConsortiumFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::screen(), self::buy(), self::values());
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

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screen(): array
    {
        return [
            'MEIO.UI.cons.tab.buy' => ['Acquisto', 'Buy', 'Einkauf', 'Achat'],
            'MEIO.UI.cons.tab.consortium' => ['Consorzio di acquisto', 'Purchasing consortium', 'Einkaufsverbund', "Groupement d'achat"],
            'MEIO.UI.cons.title' => ['Consorzio di acquisto', 'Purchasing consortium', 'Einkaufsverbund', "Groupement d'achat"],
            'MEIO.UI.cons.hint' => [
                'Più aziende aggregano il fabbisogno netto per ottenere lo scaglione di prezzo del fornitore; il costo è ripartito al centesimo. Un\'azienda partecipa solo dopo aver accettato l\'invito.',
                'Several companies pool their net requirements to reach the supplier price break; the cost is allocated to the cent. A company takes part only after accepting the invitation.',
                'Mehrere Unternehmen bündeln ihren Nettobedarf, um die Preisstaffel des Lieferanten zu erreichen; die Kosten werden auf den Rappen genau verteilt. Ein Unternehmen nimmt erst nach der Annahme der Einladung teil.',
                "Plusieurs entreprises regroupent leur besoin net pour atteindre le palier de prix du fournisseur ; le coût est réparti au centime près. Une entreprise ne participe qu'après avoir accepté l'invitation.",
            ],
            'MEIO.UI.cons.invitations' => ['Inviti ricevuti', 'Invitations received', 'Erhaltene Einladungen', 'Invitations reçues'],
            'MEIO.UI.cons.ownStatements' => ['I miei estratti di ripartizione', 'My allocation statements', 'Meine Verteilungsabrechnungen', 'Mes relevés de répartition'],
            'MEIO.UI.cons.mine' => ['I consorzi coordinati', 'Consortia I coordinate', 'Koordinierte Verbünde', 'Groupements coordonnés'],
            'MEIO.UI.cons.select' => ['Consorzio', 'Consortium', 'Verbund', 'Groupement'],
            'MEIO.UI.cons.selectPlaceholder' => ['Seleziona un consorzio', 'Select a consortium', 'Verbund auswählen', 'Sélectionner un groupement'],
            'MEIO.UI.cons.code' => ['Codice', 'Code', 'Code', 'Code'],
            'MEIO.UI.cons.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'MEIO.UI.cons.method' => ['Ripartizione', 'Allocation', 'Verteilung', 'Répartition'],
            'MEIO.UI.cons.create' => ['Crea consorzio', 'Create consortium', 'Verbund erstellen', 'Créer le groupement'],
            'MEIO.UI.cons.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'MEIO.UI.cons.accept' => ['Accetta', 'Accept', 'Annehmen', 'Accepter'],
            'MEIO.UI.cons.decline' => ['Rifiuta', 'Decline', 'Ablehnen', 'Refuser'],
            'MEIO.UI.cons.withdraw' => ['Esci dal consorzio', 'Withdraw', 'Austreten', 'Se retirer'],
            'MEIO.UI.cons.members' => ['Membri', 'Members', 'Mitglieder', 'Membres'],
            'MEIO.UI.cons.company' => ['Azienda', 'Company', 'Unternehmen', 'Entreprise'],
            'MEIO.UI.cons.share' => ['Quota fissa (%)', 'Fixed share (%)', 'Fester Anteil (%)', 'Part fixe (%)'],
            'MEIO.UI.cons.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'MEIO.UI.cons.unassigned' => ['Quota non assegnata: {share} %', 'Unassigned share: {share} %', 'Nicht zugewiesener Anteil: {share} %', 'Part non attribuée : {share} %'],
            'MEIO.UI.cons.inviteId' => ['ID dell\'azienda da invitare', 'ID of the company to invite', 'ID des einzuladenden Unternehmens', "ID de l'entreprise à inviter"],
            'MEIO.UI.cons.invite' => ['Invita', 'Invite', 'Einladen', 'Inviter'],
            'MEIO.UI.cons.breaks' => ['Scaglioni di prezzo del fornitore', 'Supplier price breaks', 'Preisstaffeln des Lieferanten', 'Paliers de prix du fournisseur'],
            'MEIO.UI.cons.breaksHint' => [
                'Dalla quantità consolidata indicata si applica il prezzo unitario; senza SKU lo scaglione vale per tutti gli articoli.',
                'From the consolidated quantity given the unit price applies; without a SKU the break applies to every item.',
                'Ab der angegebenen gebündelten Menge gilt der Stückpreis; ohne SKU gilt die Staffel für alle Artikel.',
                "À partir de la quantité consolidée indiquée le prix unitaire s'applique ; sans SKU le palier vaut pour tous les articles.",
            ],
            'MEIO.UI.cons.breakSku' => ['SKU (facoltativo)', 'SKU (optional)', 'SKU (optional)', 'SKU (facultatif)'],
            'MEIO.UI.cons.breakQuantity' => ['Quantità minima', 'Minimum quantity', 'Mindestmenge', 'Quantité minimale'],
            'MEIO.UI.cons.breakPrice' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'MEIO.UI.cons.addBreak' => ['Aggiungi scaglione', 'Add break', 'Staffel hinzufügen', 'Ajouter un palier'],
            'MEIO.UI.cons.saveBreaks' => ['Salva scaglioni', 'Save breaks', 'Staffeln speichern', 'Enregistrer les paliers'],
            'MEIO.UI.cons.runs' => ['Elaborazioni consolidate', 'Consolidated runs', 'Gebündelte Läufe', 'Calculs consolidés'],
            'MEIO.UI.cons.generate' => ['Consolida il fabbisogno', 'Consolidate demand', 'Bedarf bündeln', 'Consolider la demande'],
            'MEIO.UI.cons.runDate' => ['Data', 'Date', 'Datum', 'Date'],
            'MEIO.UI.cons.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'MEIO.UI.cons.runDetail' => ['Dettaglio elaborazione', 'Run detail', 'Laufdetails', 'Détail du calcul'],
            'MEIO.UI.cons.requisition' => ['Richiesta d\'acquisto {number}', 'Purchase requisition {number}', 'Bestellanforderung {number}', "Demande d'achat {number}"],
            'MEIO.UI.cons.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'MEIO.UI.cons.order' => ['Crea bozza di richiesta d\'acquisto', 'Create requisition draft', 'Bestellanforderungsentwurf erstellen', "Créer le brouillon de demande d'achat"],
            'MEIO.UI.cons.cancel' => ['Annulla', 'Cancel', 'Stornieren', 'Annuler'],
            'MEIO.UI.cons.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'MEIO.UI.cons.baseUnitPrice' => ['Prezzo base', 'Base price', 'Basispreis', 'Prix de base'],
            'MEIO.UI.cons.unitPrice' => ['Prezzo applicato', 'Applied price', 'Angewandter Preis', 'Prix appliqué'],
            'MEIO.UI.cons.baseAmount' => ['Valore senza consorzio', 'Value without consortium', 'Wert ohne Verbund', 'Valeur sans groupement'],
            'MEIO.UI.cons.amount' => ['Importo ripartito', 'Allocated amount', 'Verteilter Betrag', 'Montant réparti'],
            'MEIO.UI.cons.savings' => ['Risparmio', 'Savings', 'Einsparung', 'Économie'],
            'MEIO.UI.cons.statements' => ['Estratti di ripartizione per membro', 'Allocation statements per member', 'Verteilungsabrechnungen je Mitglied', 'Relevés de répartition par membre'],
            'MEIO.UI.cons.toast.saved' => ['Consorzio salvato.', 'Consortium saved.', 'Verbund gespeichert.', 'Groupement enregistré.'],
            'MEIO.UI.cons.toast.invited' => ['Invito inviato.', 'Invitation sent.', 'Einladung gesendet.', 'Invitation envoyée.'],
            'MEIO.UI.cons.toast.removed' => ['Membro rimosso.', 'Member removed.', 'Mitglied entfernt.', 'Membre retiré.'],
            'MEIO.UI.cons.toast.answered' => ['Risposta registrata.', 'Answer recorded.', 'Antwort erfasst.', 'Réponse enregistrée.'],
            'MEIO.UI.cons.toast.generated' => ['Fabbisogno consolidato e ripartito.', 'Demand consolidated and allocated.', 'Bedarf gebündelt und verteilt.', 'Demande consolidée et répartie.'],
            'MEIO.UI.cons.toast.run_approve' => ['Elaborazione approvata.', 'Run approved.', 'Lauf genehmigt.', 'Calcul approuvé.'],
            'MEIO.UI.cons.toast.run_order' => ['Bozza di richiesta d\'acquisto creata.', 'Requisition draft created.', 'Bestellanforderungsentwurf erstellt.', "Brouillon de demande d'achat créé."],
            'MEIO.UI.cons.toast.run_cancel' => ['Elaborazione annullata.', 'Run cancelled.', 'Lauf storniert.', 'Calcul annulé.'],
            'MEIO.UI.cons.toast.draftCreated' => ['Bozza di richiesta d\'acquisto creata.', 'Requisition draft created.', 'Bestellanforderungsentwurf erstellt.', "Brouillon de demande d'achat créé."],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function buy(): array
    {
        return [
            'MEIO.UI.cons.buy.title' => ['Quantità d\'acquisto suggerite', 'Suggested purchase quantities', 'Vorgeschlagene Bestellmengen', "Quantités d'achat suggérées"],
            'MEIO.UI.cons.buy.hint' => [
                'Il fabbisogno che i trasferimenti tra filiali non coprono. Le righe scelte diventano una bozza di richiesta d\'acquisto.',
                'The need the inter-branch transfers do not cover. The chosen rows become one purchase requisition draft.',
                'Der Bedarf, den die Filialtransfers nicht decken. Die gewählten Zeilen werden zu einem Bestellanforderungsentwurf.',
                "Le besoin que les transferts entre succursales ne couvrent pas. Les lignes choisies deviennent un brouillon de demande d'achat.",
            ],
            'MEIO.UI.cons.buy.selected' => ['{count} righe selezionate, quantità {quantity}', '{count} rows selected, quantity {quantity}', '{count} Zeilen gewählt, Menge {quantity}', '{count} lignes sélectionnées, quantité {quantity}'],
            'MEIO.UI.cons.buy.create' => ['Crea bozza di richiesta d\'acquisto', 'Create requisition draft', 'Bestellanforderungsentwurf erstellen', "Créer le brouillon de demande d'achat"],
            'MEIO.UI.cons.buy.selectAll' => ['Seleziona tutte le righe', 'Select all rows', 'Alle Zeilen auswählen', 'Sélectionner toutes les lignes'],
            'MEIO.UI.cons.buy.quantity' => ['Quantità suggerita', 'Suggested quantity', 'Vorgeschlagene Menge', 'Quantité suggérée'],
            'MEIO.UI.cons.buy.empty' => ['Nessuna quantità d\'acquisto da trasformare in richiesta.', 'No purchase quantity left to turn into a requisition.', 'Keine Bestellmenge mehr für eine Bestellanforderung.', "Aucune quantité d'achat à convertir en demande."],
            'MEIO.UI.cons.buy.history' => ['Bozze già create', 'Drafts already created', 'Bereits erstellte Entwürfe', 'Brouillons déjà créés'],
            'MEIO.UI.cons.buy.requisition' => ['Richiesta d\'acquisto', 'Purchase requisition', 'Bestellanforderung', "Demande d'achat"],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'MEIO.V.cons_member_INVITED' => ['Invitata', 'Invited', 'Eingeladen', 'Invitée'],
            'MEIO.V.cons_member_ACCEPTED' => ['Accettato', 'Accepted', 'Angenommen', 'Accepté'],
            'MEIO.V.cons_member_DECLINED' => ['Rifiutato', 'Declined', 'Abgelehnt', 'Refusé'],
            'MEIO.V.cons_member_WITHDRAWN' => ['Uscita', 'Withdrawn', 'Ausgetreten', 'Retirée'],
            'MEIO.V.cons_method_quantity' => ['Per quantità', 'By quantity', 'Nach Menge', 'Par quantité'],
            'MEIO.V.cons_method_value' => ['Per valore', 'By value', 'Nach Wert', 'Par valeur'],
            'MEIO.V.cons_method_fixed_share' => ['Quota fissa', 'Fixed share', 'Fester Anteil', 'Part fixe'],
            'MEIO.V.cons_run_DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'MEIO.V.cons_run_APPROVED' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvé'],
            'MEIO.V.cons_run_ORDERED' => ['Ordinata', 'Ordered', 'Bestellt', 'Commandé'],
            'MEIO.V.cons_run_CANCELLED' => ['Annullata', 'Cancelled', 'Storniert', 'Annulé'],
        ];
    }
}
